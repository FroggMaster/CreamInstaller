using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using CreamInstaller.Forms;
using CreamInstaller.Resources;

namespace CreamInstaller.Utility;

internal static class SafeIO
{
    internal static bool DirectoryExists(this string directoryPath) => Directory.Exists(directoryPath);

    internal static void CreateDirectory(this string directoryPath, bool crucial = false, Form form = null)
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
                    directoryPath.IOWarn("Failed to create a crucial directory", e, form) is not DialogResult.OK)
                    break;
            }
    }

    internal static void MoveDirectory(this string directoryPath, string newDirectoryPath, bool crucial = false,
        Form form = null)
    {
        if (!directoryPath.DirectoryExists())
            return;
        // Directory.Move cannot move a directory across volumes (different path roots); fall back to a
        // recursive copy followed by deletion of the source so the migration still succeeds.
        bool acrossVolumes = !AreSameVolume(directoryPath, newDirectoryPath);
        while (!Program.Canceled)
            try
            {
                if (acrossVolumes)
                {
                    CopyDirectory(directoryPath, newDirectoryPath);
                    Directory.Delete(directoryPath, true);
                }
                else
                    Directory.Move(directoryPath, newDirectoryPath);
                return;
            }
            catch (Exception e)
            {
                if (!crucial || !directoryPath.DirectoryExists() ||
                    directoryPath.IOWarn("Failed to move a crucial directory", e, form) is not DialogResult.OK)
                    break;
            }
    }

    private static bool AreSameVolume(string firstPath, string secondPath)
    {
        string firstRoot = Path.GetPathRoot(Path.GetFullPath(firstPath));
        string secondRoot = Path.GetPathRoot(Path.GetFullPath(secondPath));
        return string.Equals(firstRoot, secondRoot, StringComparison.OrdinalIgnoreCase);
    }

    private static void CopyDirectory(string sourceDirectory, string destinationDirectory)
    {
        _ = Directory.CreateDirectory(destinationDirectory);
        foreach (string file in Directory.EnumerateFiles(sourceDirectory))
            File.Copy(file, Path.Combine(destinationDirectory, Path.GetFileName(file)), true);
        foreach (string subDirectory in Directory.EnumerateDirectories(sourceDirectory))
            CopyDirectory(subDirectory, Path.Combine(destinationDirectory, Path.GetFileName(subDirectory)));
    }

    internal static void DeleteDirectory(this string directoryPath, bool crucial = false, Form form = null)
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
                                 DialogResult.OK)
                    break;
            }
    }

    internal static IEnumerable<string> EnumerateDirectory(this string directoryPath, string filePattern,
        bool subdirectories = false, bool crucial = false,
        Form form = null)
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
                                 DialogResult.OK)
                    break;
            }

        return [];
    }

    internal static IEnumerable<string> EnumerateSubdirectories(this string directoryPath, string directoryPattern,
        bool subdirectories = false,
        bool crucial = false, Form form = null)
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
                                 form) is not DialogResult.OK)
                    break;
            }

        return [];
    }

    internal static bool FileExists(this string filePath) => File.Exists(filePath);

    internal static FileStream CreateFile(this string filePath, bool crucial = false, Form form = null)
    {
        while (!Program.Canceled)
            try
            {
                return File.Create(filePath);
            }
            catch (Exception e)
            {
                if (!crucial || filePath.IOWarn("Failed to create a crucial file", e, form) is not DialogResult.OK)
                    break;
            }

        return null;
    }

    internal static void MoveFile(this string filePath, string newFilePath, bool crucial = false, Form form = null)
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
                    filePath.IOWarn("Failed to move a crucial file", e, form) is not DialogResult.OK)
                    break;
            }
    }

    internal static void DeleteFile(this string filePath, bool crucial = false, Form form = null)
    {
        if (!filePath.FileExists())
            return;
        while (!Program.Canceled)
            try
            {
                File.Delete(filePath);
                filePath.InvalidateMd5Cache();
                return;
            }
            catch (Exception e)
            {
                if (!crucial || !filePath.FileExists() ||
                    filePath.IOWarn("Failed to delete a crucial file", e, form) is not DialogResult.OK)
                    break;
            }
    }

    internal static string ReadFile(this string filePath, bool crucial = false, Form form = null,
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
                    filePath.IOWarn("Failed to read a crucial file", e, form) is not DialogResult.OK)
                    break;
            }

        return null;
    }

    internal static byte[] ReadFileBytes(this string filePath, bool crucial = false, Form form = null)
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
                    filePath.IOWarn("Failed to read a crucial file", e, form) is not DialogResult.OK)
                    break;
            }

        return null;
    }

    internal static void WriteFile(this string filePath, string text, bool crucial = false, Form form = null,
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
                if (!crucial || filePath.IOWarn("Failed to write a crucial file", e, form) is not DialogResult.OK)
                    break;
            }
    }

    internal static void ExtractZip(this string archivePath, string destinationPath, bool crucial = false,
        Form form = null)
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
                    archivePath.IOWarn("Failed to extract a crucial zip file", e, form) is not DialogResult.OK)
                    break;
            }
    }

    internal static DialogResult IOWarn(this string filePath, string message, Exception e, Form form = null)
    {
        form ??= Form.ActiveForm;
        if (form is null || !form.InvokeRequired)
            return filePath.IOWarnInternal(message, e, form);
        return form.Invoke(() => filePath.IOWarnInternal(message, e, form));
    }

    private static DialogResult IOWarnInternal(this string filePath, string message, Exception e, Form form = null)
    {
        string path = filePath.ResolvePath() ?? filePath;
        int code = e.HResult & 0x0000FFFF;
        bool blocked = code is Antivirus.ErrorVirusInfected or Antivirus.ErrorVirusDeleted ||
                       Antivirus.IsBlocked(e);
        string description = message + ": " + path + "\n\n";
        string exclusionFile = null;
        string exclusionFolder = null;
        bool fileExcluded = false;
        bool folderExcluded = false;
        if (blocked)
        {
            // The unlocker components are known good, so the protection product is the problem here.
            // Never repeat its wording, which tells the user the file is a virus.
            Antivirus.Report($"Protection software blocked access to: {path}", LogTextBox.Warning);
            if (Antivirus.IsDefenderActive())
            {
                exclusionFile = Antivirus.GetExclusionTarget(filePath);
                exclusionFolder = Antivirus.GetExclusionFolder(filePath);
                // An exclusion that is already in place is not offered again.
                fileExcluded = exclusionFile is not null && Antivirus.HasExclusion(exclusionFile);
                folderExcluded = exclusionFolder is not null && Antivirus.HasExclusion(exclusionFolder);
                if (fileExcluded)
                    Antivirus.Report($"Windows Defender already excludes: {exclusionFile}", LogTextBox.Warning);
            }
            else
                Antivirus.Report("Microsoft Defender is not the active protection, so an exclusion cannot " +
                                 "be added automatically. Add it manually in your antivirus software.",
                    LogTextBox.Warning);

            description = Antivirus.BuildBlockedDescription(message, path, exclusionFile, fileExcluded,
                folderExcluded);
        }
        else
            switch (code) // https://learn.microsoft.com/en-us/windows/win32/debug/system-error-codes#system-error-codes
            {
                case 5: // ERROR_ACCESS_DENIED
                case 32: // ERROR_SHARING_VIOLATION
                case 33: // ERROR_LOCK_VIOLATION
                    description += e.Message + "\n\n";
                    description += "Please close the program/game and press retry to continue . . . ";
                    break;
                default:
                    description += e.FormatException();
                    break;
            }

        while (true)
        {
            using DialogForm dialogForm = new(form);
            DialogResult result = dialogForm.Show(SystemIcons.Warning, description, "Retry", "Cancel",
                fileExclusionButtonText: exclusionFile is null || fileExcluded ? null : "Add File Exclusion",
                folderExclusionButtonText: exclusionFolder is null || folderExcluded ? null : "Add Folder Exclusion",
                descriptionMaximumWidth: 1200);
            if (result is DialogResult.OK)
            {
                // The exclusion can already be in place while Windows is still applying it, so the file is
                // given time to become accessible instead of asking again right away.
                if (fileExcluded && !Antivirus.WaitForUnblock(exclusionFile))
                    Antivirus.Report(
                        $"Windows is still blocking {Path.GetFileName(exclusionFile)}, " +
                        "press retry in a moment", LogTextBox.Warning);
                return DialogResult.OK;
            }
            string exclusionPath = result is DialogForm.FileExclusionResult
                ? exclusionFile
                : result is DialogForm.FolderExclusionResult
                    ? exclusionFolder
                    : null;
            if (exclusionPath is not null)
            {
                if (Antivirus.TryAddExclusion(exclusionPath, exclusionFile, out string exclusionError))
                {
                    // Defender applies the exclusion asynchronously, so the file can still be blocked right
                    // after it was added. Wait for it before the file is written again.
                    if (!Antivirus.WaitForUnblock(exclusionFile))
                        Antivirus.Report(
                            $"Windows is still blocking {Path.GetFileName(exclusionFile)}, " +
                            "press retry in a moment", LogTextBox.Warning);
                    // Protection software usually removes the file it blocked, so it is written again
                    // before the caller retries the operation.
                    if (exclusionFile is not null && !Antivirus.CanReadFile(exclusionFile))
                        Antivirus.Report(
                            $"Warning: {Path.GetFileName(exclusionFile)} is missing, AntiVirus may have removed it, " +
                            "redeploying", LogTextBox.Warning);
                    _ = Antivirus.TryRedeploy(exclusionFile);
                    // The file that was just written can be blocked again while it is scanned, so wait
                    // for it as well. Otherwise the caller retries into the same block.
                    if (!Antivirus.WaitForUnblock(exclusionFile))
                        Antivirus.Report(
                            $"Windows is still scanning {Path.GetFileName(exclusionFile)}, " +
                            "press retry in a moment", LogTextBox.Warning);
                    return DialogResult.OK; // The blocked operation is retried by the caller.
                }
                using DialogForm errorForm = new(form);
                errorForm.Show(SystemIcons.Warning,
                    "The exclusion could not be added: " + exclusionError + "\n" +
                    "Add the exclusion manually in your anti-virus software, then press retry to continue . . . ",
                    "OK");
                continue;
            }

            Program.Canceled = true;
            return result;
        }
    }
}