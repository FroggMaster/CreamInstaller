using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Diagnostics;
using System.Formats.Tar;
using System.Linq;
using System.Text;

namespace CreamInstaller.Utility;

internal static class SafeIO
{
    internal static bool DirectoryExists(this string directoryPath) => Directory.Exists(directoryPath);

    internal static void CreateDirectory(this string directoryPath, bool crucial = false, object form = null)
    {
        if (directoryPath.DirectoryExists())
            return;
        while (!Program.Canceled)
            try
            {
                _ = Directory.CreateDirectory(directoryPath);
                return;
            }
            catch (Exception e)
            {
                if (!crucial || directoryPath.DirectoryExists() ||
                    directoryPath.IOWarn("Failed to create a crucial directory", e, form) is not true)
                    break;
            }
    }

    internal static void MoveDirectory(this string directoryPath, string newDirectoryPath, bool crucial = false,
        object form = null)
    {
        if (!directoryPath.DirectoryExists())
            return;
        while (!Program.Canceled)
            try
            {
                Directory.Move(directoryPath, newDirectoryPath);
                return;
            }
            catch (Exception e)
            {
                if (!crucial || !directoryPath.DirectoryExists() ||
                    directoryPath.IOWarn("Failed to move a crucial directory", e, form) is not true)
                    break;
            }
    }

    internal static void DeleteDirectory(this string directoryPath, bool crucial = false, object form = null)
    {
        if (!directoryPath.DirectoryExists())
            return;
        while (!Program.Canceled)
            try
            {
                Directory.Delete(directoryPath, true);
                return;
            }
            catch (Exception e)
            {
                if (!crucial || !directoryPath.DirectoryExists()
                             || directoryPath.IOWarn("Failed to delete a crucial directory", e, form) is not
                                 true)
                    break;
            }
    }

    internal static IEnumerable<string> EnumerateDirectory(this string directoryPath, string filePattern,
        bool subdirectories = false, bool crucial = false,
        object form = null)
    {
        if (!directoryPath.DirectoryExists())
            return [];
        while (!Program.Canceled)
            try
            {
                return subdirectories
                    ? Directory.EnumerateFiles(directoryPath, filePattern,
                        new EnumerationOptions { RecurseSubdirectories = true })
                    : Directory.EnumerateFiles(directoryPath, filePattern);
            }
            catch (Exception e)
            {
                if (!crucial || !directoryPath.DirectoryExists()
                             || directoryPath.IOWarn("Failed to enumerate a crucial directory's files", e, form) is not
                                 true)
                    break;
            }

        return [];
    }

    internal static IEnumerable<string> EnumerateSubdirectories(this string directoryPath, string directoryPattern,
        bool subdirectories = false,
        bool crucial = false, object form = null)
    {
        if (!directoryPath.DirectoryExists())
            return [];
        while (!Program.Canceled)
            try
            {
                return subdirectories
                    ? Directory.EnumerateDirectories(directoryPath, directoryPattern,
                        new EnumerationOptions { RecurseSubdirectories = true })
                    : Directory.EnumerateDirectories(directoryPath, directoryPattern);
            }
            catch (Exception e)
            {
                if (!crucial || !directoryPath.DirectoryExists()
                             || directoryPath.IOWarn("Failed to enumerate a crucial directory's subdirectories", e,
                                 form) is not true)
                    break;
            }

        return [];
    }

    internal static bool FileExists(this string filePath) => File.Exists(filePath);

    internal static FileStream CreateFile(this string filePath, bool crucial = false, object form = null)
    {
        while (!Program.Canceled)
            try
            {
                return File.Create(filePath);
            }
            catch (Exception e)
            {
                if (!crucial || filePath.IOWarn("Failed to create a crucial file", e, form) is not true)
                    break;
            }

        return null;
    }

    internal static void MoveFile(this string filePath, string newFilePath, bool crucial = false, object form = null)
    {
        if (!filePath.FileExists())
            return;
        while (!Program.Canceled)
            try
            {
                File.Move(filePath, newFilePath);
                return;
            }
            catch (Exception e)
            {
                if (!crucial || !filePath.FileExists() ||
                    filePath.IOWarn("Failed to move a crucial file", e, form) is not true)
                    break;
            }
    }

    internal static void DeleteFile(this string filePath, bool crucial = false, object form = null)
    {
        if (!filePath.FileExists())
            return;
        while (!Program.Canceled)
            try
            {
                File.Delete(filePath);
                return;
            }
            catch (Exception e)
            {
                if (!crucial || !filePath.FileExists() ||
                    filePath.IOWarn("Failed to delete a crucial file", e, form) is not true)
                    break;
            }
    }

    internal static string ReadFile(this string filePath, bool crucial = false, object form = null,
        Encoding encoding = null)
    {
        if (!filePath.FileExists())
            return null;
        while (!Program.Canceled)
            try
            {
                return File.ReadAllText(filePath, encoding ?? Encoding.UTF8);
            }
            catch (Exception e)
            {
                if (!crucial || !filePath.FileExists() ||
                    filePath.IOWarn("Failed to read a crucial file", e, form) is not true)
                    break;
            }

        return null;
    }

    internal static byte[] ReadFileBytes(this string filePath, bool crucial = false, object form = null)
    {
        if (!filePath.FileExists())
            return null;
        while (!Program.Canceled)
            try
            {
                return File.ReadAllBytes(filePath);
            }
            catch (Exception e)
            {
                if (!crucial || !filePath.FileExists() ||
                    filePath.IOWarn("Failed to read a crucial file", e, form) is not true)
                    break;
            }

        return null;
    }

    internal static void WriteFile(this string filePath, string text, bool crucial = false, object form = null,
        Encoding encoding = null)
    {
        while (!Program.Canceled)
            try
            {
                File.WriteAllText(filePath, text, encoding ?? Encoding.UTF8);
                return;
            }
            catch (Exception e)
            {
                if (!crucial || filePath.IOWarn("Failed to write a crucial file", e, form) is not true)
                    break;
            }
    }

    internal static void ExtractZip(this string archivePath, string destinationPath, bool crucial = false,
        object form = null)
    {
        if (!archivePath.FileExists())
            return;
        while (!Program.Canceled)
            try
            {
                ZipFile.ExtractToDirectory(archivePath, destinationPath);
                return;
            }
            catch (Exception e)
            {
                if (!crucial || !archivePath.FileExists() ||
                    archivePath.IOWarn("Failed to extract a crucial zip file", e, form) is not true)
                    break;
            }
    }


    internal static void ExtractTarGz(this string archivePath, string destinationPath, bool crucial = false,
        object form = null)
    {
        if (!archivePath.FileExists())
            return;
        while (!Program.Canceled)
            try
            {
                using FileStream fs = File.OpenRead(archivePath);
                using GZipStream gz = new(fs, CompressionMode.Decompress);
                using TarReader reader = new(gz);
                Directory.CreateDirectory(destinationPath);
                TarEntry entry;
                while ((entry = reader.GetNextEntry()) is not null)
                {
                    if (Program.Canceled)
                        break;
                    if (entry.EntryType is TarEntryType.RegularFile or TarEntryType.V7RegularFile)
                    {
                        string outPath = Path.Combine(destinationPath, entry.Name);
                        // guard against ../ escapes
                        string root = Path.GetFullPath(destinationPath) + Path.DirectorySeparatorChar;
                        string full = Path.GetFullPath(outPath);
                        if (!full.StartsWith(root, StringComparison.Ordinal))
                            continue;
                        Directory.CreateDirectory(Path.GetDirectoryName(full));
                        using FileStream outFs = File.Create(full);
                        entry.DataStream?.CopyTo(outFs);
                        // preserve execute bit when present
                        if (entry.Mode != 0) // any exec bit (0100 1001 octal-ish check)
                            try { using Process chmod = Process.Start(new ProcessStartInfo("chmod", $"+x \"{full}\"") { UseShellExecute = false }); chmod?.WaitForExit(2000); } catch { }
                    }
                    else if (entry.EntryType is TarEntryType.Directory)
                    {
                        Directory.CreateDirectory(Path.Combine(destinationPath, entry.Name));
                    }
                }
                return;
            }
            catch (Exception e)
            {
                if (!crucial || !archivePath.FileExists() ||
                    archivePath.IOWarn("Failed to extract a crucial tar.gz file", e, form) is not true)
                    break;
            }
    }

    internal static bool IOWarn(this string filePath, string message, Exception e, object form = null)
    {
        // UI is decoupled: the view layer registers a retry prompt via Dialogs.PromptRetry.
        if (Program.Dialog?.Invoke(new DialogRequest(filePath, message, e)) is not true)
        {
            Program.Canceled = true;
            return false;
        }
        return true;
    }
}
