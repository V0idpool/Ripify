#nullable enable

using System;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

namespace Ripify.Helpers
{
    internal static class SaveFiles
    {
        private const int CopyBufferSize = 81920;

        private static string? FindResourceName(Assembly assy, string resourceName)
        {
            foreach (string resource in assy.GetManifestResourceNames())
            {
                if (resource.Contains(resourceName, StringComparison.OrdinalIgnoreCase))
                    return resource;
            }
            return null;
        }

        public static bool SaveToDisk(string resourceName, string fileName)
        {
            if (string.IsNullOrWhiteSpace(resourceName) || string.IsNullOrWhiteSpace(fileName))
                return false;

            var assy = Assembly.GetExecutingAssembly();
            string? matchedResource = FindResourceName(assy, resourceName);
            if (matchedResource == null)
                return false;

            using Stream? resourceStream = assy.GetManifestResourceStream(matchedResource);
            if (resourceStream is null)
                return false;

            string? dir = Path.GetDirectoryName(fileName);
            if (!string.IsNullOrEmpty(dir))
                Directory.CreateDirectory(dir);

            string tempPath = $"{fileName}.{Guid.NewGuid():N}.tmp";
            try
            {
                using (var outputStream = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None, CopyBufferSize))
                {
                    resourceStream.CopyTo(outputStream, CopyBufferSize);
                }

                File.Move(tempPath, fileName, overwrite: true);
                return true;
            }
            catch
            {
                try { if (File.Exists(tempPath)) File.Delete(tempPath); } catch { }
                throw;
            }
        }

        public static async Task<bool> SaveToDiskAsync(string resourceName, string fileName, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(resourceName) || string.IsNullOrWhiteSpace(fileName))
                return false;

            var assy = Assembly.GetExecutingAssembly();
            string? matchedResource = FindResourceName(assy, resourceName);
            if (matchedResource == null)
                return false;

            await using Stream? resourceStream = assy.GetManifestResourceStream(matchedResource);
            if (resourceStream is null)
                return false;

            string? dir = Path.GetDirectoryName(fileName);
            if (!string.IsNullOrEmpty(dir))
                Directory.CreateDirectory(dir);

            string tempPath = $"{fileName}.{Guid.NewGuid():N}.tmp";
            try
            {
                await using (var outputStream = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None, CopyBufferSize, useAsync: true))
                {
                    await resourceStream.CopyToAsync(outputStream, CopyBufferSize, ct).ConfigureAwait(false);
                }

                File.Move(tempPath, fileName, overwrite: true);
                return true;
            }
            catch
            {
                try { if (File.Exists(tempPath)) File.Delete(tempPath); } catch { }
                throw;
            }
        }
    }
}
