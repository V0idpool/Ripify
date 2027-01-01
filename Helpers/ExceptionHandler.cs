#nullable enable

using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ripify.Helpers
{
    internal static class ExceptionHandler
    {
        private const long MaxLogBytes = 5 * 1024 * 1024;
        private static readonly object LogLock = new();
        private static readonly UTF8Encoding Utf8NoBom = new(encoderShouldEmitUTF8Identifier: false);

        public static string GetLogFilePath()
        {
            string logFilePath = AppPaths.LogFilePath;

            lock (LogLock)
            {
                EnsureLogFileLocked(logFilePath);
            }

            return logFilePath;
        }

        private static void EnsureLogFileLocked(string logFilePath)
        {
            try
            {
                if (File.Exists(logFilePath))
                {
                    var info = new FileInfo(logFilePath);
                    if (info.Length >= MaxLogBytes)
                    {
                        string rotatedPath = Path.Combine(
                            Path.GetDirectoryName(logFilePath) ?? AppPaths.DataDirectory,
                            "log_file.1.txt");
                        try { File.Move(logFilePath, rotatedPath, overwrite: true); } catch { }
                    }
                }

                if (!File.Exists(logFilePath))
                {
                    using var fs = new FileStream(logFilePath, FileMode.CreateNew, FileAccess.Write, FileShare.ReadWrite);
                    using var writer = new StreamWriter(fs, Utf8NoBom);
                    writer.WriteLine($"--- Ripify Log Started {DateTime.Now:yyyy-MM-dd HH:mm:ss} ---");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Failed to initialize/rotate log file: {ex.Message}");
            }
        }

        private static void AppendLines(string content)
        {
            string logFilePath = AppPaths.LogFilePath;
            lock (LogLock)
            {
                try
                {
                    EnsureLogFileLocked(logFilePath);
                    using var fs = new FileStream(logFilePath, FileMode.Append, FileAccess.Write, FileShare.ReadWrite);
                    using var writer = new StreamWriter(fs, Utf8NoBom);
                    writer.Write(content);
                }
                catch (Exception logEx)
                {
                    Debug.WriteLine("Logging failed: " + logEx.Message);
                }
            }
        }

        public static void LogError(Exception? ex)
        {
            if (ex == null) return;

            var sb = new StringBuilder();
            sb.AppendLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] - ERROR ({ex.GetType().FullName}): {ex.Message}");
            if (!string.IsNullOrWhiteSpace(ex.StackTrace))
                sb.AppendLine(ex.StackTrace);

            Exception? inner = ex.InnerException;
            while (inner != null)
            {
                sb.AppendLine($"  ---> ({inner.GetType().FullName}): {inner.Message}");
                if (!string.IsNullOrWhiteSpace(inner.StackTrace))
                    sb.AppendLine(inner.StackTrace);
                inner = inner.InnerException;
            }
            sb.AppendLine();

            AppendLines(sb.ToString());
            Debug.WriteLine(sb.ToString());
        }

        public static void LogMessage(string message)
        {
            string entry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] - INFO: {message}";
            AppendLines(entry + Environment.NewLine);
            Debug.WriteLine(entry);
        }

        public static void LogInternalError(string message)
        {
            string entry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] - INTERNAL: {message}{Environment.NewLine}{Environment.NewLine}";
            AppendLines(entry);
            Debug.WriteLine(entry);
        }

        public static void LogDownload(string message)
        {
            string entry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] - DL: {message}";
            AppendLines(entry + Environment.NewLine);
            Debug.WriteLine(entry);
        }

        public static void UnhandledExceptionHandler(object sender, UnhandledExceptionEventArgs e)
        {
            if (e.ExceptionObject is Exception exception)
            {
                LogError(exception);
            }
            else if (e.ExceptionObject != null)
            {
                LogInternalError($"Unhandled non-Exception object: {e.ExceptionObject}");
            }
        }

        public static void ThreadExceptionHandler(object sender, ThreadExceptionEventArgs e)
        {
            LogError(e.Exception);
            try
            {
                MessageBox.Show(
                    $"An unexpected error occurred:\n{e.Exception.Message}\n\nDetails were saved to log_file.txt.",
                    "Ripify Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch { }
        }

        public static void UnobservedTaskExceptionHandler(object? sender, UnobservedTaskExceptionEventArgs e)
        {
            LogError(e.Exception);
            e.SetObserved();
        }
    }
}
