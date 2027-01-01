#nullable enable

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Ripify.Helpers
{
    public sealed class ProcessRunOptions
    {
        public bool CaptureStdout { get; init; }
        public bool CaptureStderr { get; init; }
        public Action<string>? OnStdoutLine { get; init; }
        public Action<string>? OnStderrLine { get; init; }
        public TimeSpan? Timeout { get; init; }
        public string? WorkingDirectory { get; init; }
        public Encoding? StandardOutputEncoding { get; init; }
        public Encoding? StandardErrorEncoding { get; init; }
    }

    public sealed record ProcessResult(
        int ExitCode,
        string Stdout,
        string Stderr,
        bool TimedOut);

    public static class ProcessRunner
    {
        public static async Task<ProcessResult> RunAsync(
            string fileName,
            IEnumerable<string> arguments,
            ProcessRunOptions? options = null,
            CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();

            options ??= new ProcessRunOptions();
            bool redirectStdout = options.CaptureStdout || options.OnStdoutLine != null;
            bool redirectStderr = options.CaptureStderr || options.OnStderrLine != null;

            var psi = new ProcessStartInfo
            {
                FileName = fileName,
                UseShellExecute = false,
                RedirectStandardOutput = redirectStdout,
                RedirectStandardError = redirectStderr,
                CreateNoWindow = true
            };

            if (!string.IsNullOrWhiteSpace(options.WorkingDirectory))
                psi.WorkingDirectory = options.WorkingDirectory;

            if (redirectStdout && options.StandardOutputEncoding != null)
                psi.StandardOutputEncoding = options.StandardOutputEncoding;

            if (redirectStderr && options.StandardErrorEncoding != null)
                psi.StandardErrorEncoding = options.StandardErrorEncoding;

            foreach (string arg in arguments)
            {
                psi.ArgumentList.Add(arg);
            }

            using var process = new Process { StartInfo = psi };
            if (!process.Start())
                throw new InvalidOperationException($"Could not start process '{Path.GetFileName(fileName)}'.");

            using var linkedCts = options.Timeout.HasValue
                ? CancellationTokenSource.CreateLinkedTokenSource(ct)
                : null;

            bool timedOut = false;
            if (linkedCts != null && options.Timeout.HasValue && options.Timeout.Value > TimeSpan.Zero)
                linkedCts.CancelAfter(options.Timeout.Value);

            CancellationToken effectiveCt = linkedCts?.Token ?? ct;

            object killLock = new();
            bool canKill = true;

            void TryKillTree()
            {
                lock (killLock)
                {
                    if (!canKill) return;
                    try
                    {
                        if (!process.HasExited)
                            process.Kill(entireProcessTree: true);
                    }
                    catch
                    {
                        // Process may have exited or already terminated.
                    }
                }
            }

            CancellationTokenRegistration registration = effectiveCt.Register(TryKillTree);

            try
            {
                StringBuilder? stdoutSb = options.CaptureStdout ? new StringBuilder() : null;
                StringBuilder? stderrSb = options.CaptureStderr ? new StringBuilder() : null;

                Task stdoutTask = redirectStdout
                    ? DrainStreamAsync(process.StandardOutput, stdoutSb, options.OnStdoutLine)
                    : Task.CompletedTask;

                Task stderrTask = redirectStderr
                    ? DrainStreamAsync(process.StandardError, stderrSb, options.OnStderrLine)
                    : Task.CompletedTask;

                try
                {
                    await process.WaitForExitAsync(effectiveCt).ConfigureAwait(false);
                }
                catch (OperationCanceledException)
                {
                    TryKillTree();
                    timedOut = !ct.IsCancellationRequested && linkedCts is { IsCancellationRequested: true };

                    try { await Task.WhenAll(stdoutTask, stderrTask).WaitAsync(TimeSpan.FromSeconds(2)).ConfigureAwait(false); }
                    catch { }

                    if (!timedOut)
                        throw new OperationCanceledException(ct);

                    return new ProcessResult(
                        -1,
                        stdoutSb?.ToString() ?? string.Empty,
                        stderrSb?.ToString() ?? string.Empty,
                        TimedOut: true);
                }

                await Task.WhenAll(stdoutTask, stderrTask).ConfigureAwait(false);

                return new ProcessResult(
                    process.ExitCode,
                    stdoutSb?.ToString() ?? string.Empty,
                    stderrSb?.ToString() ?? string.Empty,
                    TimedOut: false);
            }
            finally
            {
                registration.Dispose();
                lock (killLock)
                {
                    canKill = false;
                }
            }
        }

        private static async Task DrainStreamAsync(StreamReader reader, StringBuilder? buffer, Action<string>? onLine)
        {
            try
            {
                while (true)
                {
                    string? line = await reader.ReadLineAsync().ConfigureAwait(false);
                    if (line == null) break;

                    buffer?.AppendLine(line);
                    if (onLine != null)
                    {
                        try { onLine(line); } catch { }
                    }
                }
            }
            catch (ObjectDisposedException) { }
            catch (InvalidOperationException) { }
            catch (IOException) { }
        }
    }
}
