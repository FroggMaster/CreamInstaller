using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CreamInstaller.Utility;

/// <summary>
/// Detects protection software interfering with file operations and can add a Microsoft Defender
/// exclusion on request. Protection products sometimes quarantine or block the unlocker
/// components this installer writes, which is a false positive rather than an actual finding.
/// </summary>
internal static class Antivirus
{
    /// <summary>ERROR_VIRUS_INFECTED.</summary>
    internal const int ErrorVirusInfected = 225;

    /// <summary>ERROR_VIRUS_DELETED.</summary>
    internal const int ErrorVirusDeleted = 226;

    /// <summary>The elevated command is cancelled by the user when this Windows error is raised.</summary>
    private const int ErrorCancelled = 1223;

    private static bool? defenderActive;

    /// <summary>The action that writes an unlocker file again, keyed by the file path.</summary>
    private static readonly ConcurrentDictionary<string, Action> Redeploys = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Receives protection-related status lines for the install window. Set only while an install or
    /// uninstall is running; the debug log receives the same events regardless.
    /// </summary>
    internal static Action<string, Color> StatusReporter { get; set; }

    /// <summary>Shows a protection-related status line in the install window and the debug log.</summary>
    internal static void Report(string message, Color color)
    {
        StatusReporter?.Invoke(message, color);
    }

    /// <summary>Registers the action that writes the given unlocker file again.</summary>
    internal static void RegisterRedeploy(string path, Action redeploy)
    {
        if (!string.IsNullOrWhiteSpace(path) && redeploy is not null)
            Redeploys[path] = redeploy;
    }

    /// <summary>
    /// Writes a registered unlocker file again. Protection software often removes the file it blocked,
    /// so the deployment has to write it once more after an exclusion was added.
    /// </summary>
    internal static bool TryRedeploy(string path)
    {
        if (string.IsNullOrWhiteSpace(path) || !Redeploys.TryGetValue(path, out Action redeploy))
            return false;
        try
        {
            redeploy();
            ProgramData.Log.Info($"[Antivirus] Wrote the unlocker file again | Path: {path}", LogDestination.Unlocker);
            Report($"Wrote {Path.GetFileName(path)} again", LogTextBox.Action);
            return true;
        }
        catch (Exception e)
        {
            ProgramData.Log.Error($"[Antivirus] Failed to write the unlocker file again | Path: {path}", e);
            Report($"Failed to write the unlocker file again: {path} ({e.Message})", LogTextBox.Error);
            return false;
        }
    }

    /// <summary>Whether the exception was caused by protection software blocking the file.</summary>
    internal static bool IsBlocked(Exception exception)
    {
        if (exception is null)
            return false;
        int code = exception.HResult & 0x0000FFFF;
        if (code is ErrorVirusInfected or ErrorVirusDeleted)
            return true;
        // Some protection products surface the block without the Windows virus error codes.
        return exception.Message.Contains("virus or potentially unwanted software",
            StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Whether Microsoft Defender is the protection currently running on this system.</summary>
    internal static bool IsDefenderActive()
    {
        if (defenderActive is { } cached)
            return cached;
        defenderActive = false;
        try
        {
            const string script =
                "$s = Get-MpComputerStatus; " +
                "if ($s.AMServiceEnabled -and $s.AntivirusEnabled -and $s.AMRunningMode -eq 'Normal') " +
                "{ 'ACTIVE' } else { 'INACTIVE' }";
            string output = RunPowerShell(script, 30000);
            defenderActive = output.Equals("ACTIVE", StringComparison.OrdinalIgnoreCase);
        }
        catch (Exception e)
        {
            ProgramData.Log.Warn($"[Antivirus] Failed to detect the active protection: {e.Message}");
        }

        ProgramData.Log.Info($"[Antivirus] Microsoft Defender active: {defenderActive.Value}");
        return defenderActive.Value;
    }

    /// <summary>The file that should be excluded when protection software blocks it.</summary>
    internal static string GetExclusionTarget(string filePath)
        => string.IsNullOrWhiteSpace(filePath) ? null : filePath;

    /// <summary>The folder that holds the blocked file, used for the folder exclusion option.</summary>
    internal static string GetExclusionFolder(string filePath)
    {
        string directory = Path.GetDirectoryName(filePath);
        return string.IsNullOrWhiteSpace(directory) ? null : directory;
    }

    /// <summary>The files and folders that Microsoft Defender currently excludes.</summary>
    internal static IReadOnlyList<string> GetExclusions()
    {
        List<string> exclusions = [];
        try
        {
            // The registry holds both file and folder exclusions, the preference only the folders.
            const string script =
                "$items = @(); " +
                "try { $items += (Get-Item 'HKLM:\\SOFTWARE\\Microsoft\\Windows Defender\\Exclusions\\Paths')" +
                ".GetValueNames() } catch {} " +
                "try { $items += (Get-MpPreference).ExclusionsPath } catch {} " +
                "$items -join '|';";
            string output = RunPowerShell(script, 30000);
            foreach (string item in output.Split('|', StringSplitOptions.RemoveEmptyEntries))
            {
                string trimmed = item.Trim();
                if (!string.IsNullOrEmpty(trimmed))
                    exclusions.Add(trimmed);
            }
        }
        catch (Exception e)
        {
            ProgramData.Log.Warn($"[Antivirus] Failed to read the Defender exclusions: {e.Message}");
        }

        return exclusions;
    }

    /// <summary>Whether the path is already excluded, either directly or through one of its parents.</summary>
    internal static bool HasExclusion(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return false;
        IReadOnlyList<string> exclusions = GetExclusions();
        foreach (string candidate in GetExclusionCandidates(path))
            foreach (string exclusion in exclusions)
                if (IsCoveredBy(Normalize(candidate), exclusion))
                    return true;

        return false;
    }

    /// <summary>
    /// The paths that can hold the exclusion for a file. A file that is reached through a junction
    /// is scanned at its real location, so both the given path and the real one are checked.
    /// </summary>
    private static List<string> GetExclusionCandidates(string path)
    {
        List<string> candidates = [path];
        string resolved = path.ResolveFinalPath();
        if (!string.IsNullOrWhiteSpace(resolved) && !resolved.Equals(path, StringComparison.OrdinalIgnoreCase))
            candidates.Add(resolved);
        string directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            string resolvedDirectory = directory.ResolveFinalPath();
            if (!string.IsNullOrWhiteSpace(resolvedDirectory))
                candidates.Add(resolvedDirectory);
        }
        return candidates;
    }

    /// <summary>Whether the path is the excluded path itself or is inside the excluded folder.</summary>
    private static bool IsCoveredBy(string path, string exclusion)
    {
        string excluded = Normalize(exclusion);
        if (excluded.Length == 0)
            return false;
        return path.Equals(excluded, StringComparison.OrdinalIgnoreCase) ||
               path.StartsWith(excluded + "\\", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Waits until protection software stops blocking the file. Defender applies exclusions
    /// asynchronously, so writing the file again right after adding one can still be blocked.
    /// </summary>
    internal static bool WaitForUnblock(string path, int timeoutMilliseconds = 20000)
    {
        if (string.IsNullOrWhiteSpace(path))
            return true;
        Stopwatch stopwatch = Stopwatch.StartNew();
        while (stopwatch.ElapsedMilliseconds < timeoutMilliseconds)
        {
            try
            {
                using FileStream stream = new(path, FileMode.OpenOrCreate, FileAccess.Read, FileShare.ReadWrite);
                return true;
            }
            catch (Exception e)
            {
                if (!IsBlocked(e))
                    return false; // Another kind of error, so waiting does not help.
            }

            Thread.Sleep(300);
        }

        return false;
    }

    /// <summary>
    /// Builds the message shown when protection software blocked a file. The wording never repeats the
    /// protection product's own description, because it tells the user the file is a virus.
    /// </summary>
    internal static string BuildBlockedDescription(string message, string path, string exclusionFile,
        bool fileExcluded, bool folderExcluded)
    {
        string description = message.Replace("crucial", "required", StringComparison.Ordinal) + ":\n" + path + "\n\n";
        description += "Your antivirus software appears to have blocked access to this file. Some antivirus " +
                       "programs may incorrectly flag CreamInstaller's unlocker components.\n\n";
        description += "Add an exclusion for the affected file in your antivirus software, then click Retry " +
                       "to continue.\n\n";
        if (!string.IsNullOrWhiteSpace(exclusionFile))
        {
            description += "Windows Defender is currently active.\n";
            if (fileExcluded)
                description += "This file is already excluded, but Windows may still be applying the exclusion. " +
                               "Press Retry in a moment if the file stays blocked.\n";
            else
            {
                description += "Use \"Add File Exclusion\" to exclude the affected file";
                if (!folderExcluded)
                    description += ", or \"Add Folder Exclusion\" to exclude its containing folder";
                description += ".\nThe exclusion is applied right away.";
            }
        }

        return description;
    }

    /// <summary>
    /// Builds the elevated command that adds the exclusions and reports the outcome. The Defender
    /// cmdlet takes both files and folders through the same parameter, so a file path excludes only
    /// that file. The command also reports an exclusion that is already in place, so it is not added
    /// twice.
    /// </summary>
    internal static string BuildExclusionScript(IEnumerable<string> paths, string resultFile)
    {
        string list = string.Join(", ", paths.Select(path => "'" + Escape(path) + "'"));
        return "$ErrorActionPreference = 'Stop'; " +
            "$existing = @(); " +
            "try { $existing += (Get-Item 'HKLM:\\SOFTWARE\\Microsoft\\Windows Defender\\Exclusions\\Paths')" +
            ".GetValueNames() } catch {} " +
            "try { $existing += (Get-MpPreference).ExclusionsPath } catch {} " +
            "$added = 0; $known = 0; $reason = ''; " +
            $"foreach ($path in @({list})) {{ " +
            "if ($existing -contains $path) { $known++ } else { " +
            "try { Add-MpPreference -ExclusionPath $path; $added++ } " +
            "catch { $reason = $_.Exception.Message } } } " +
            $"if ($added -gt 0) {{ Set-Content -LiteralPath '{Escape(resultFile)}' -Value 'OK' }} " +
            $"elseif ($known -gt 0) {{ Set-Content -LiteralPath '{Escape(resultFile)}' -Value 'EXISTS' }} " +
            $"else {{ Set-Content -LiteralPath '{Escape(resultFile)}' -Value ('FAIL: ' + $reason) }}";
    }

    /// <summary>
    /// Adds a Microsoft Defender exclusion for the given file or folder. The command runs elevated, so
    /// Windows asks the user for administrator permission before anything is changed.
    /// </summary>
    internal static bool TryAddExclusion(string path, string blockedFile, out string error)
    {
        error = null;
        if (string.IsNullOrWhiteSpace(path))
        {
            error = "No path was provided for the exclusion.";
            return false;
        }

        string resultFile = Path.Combine(Path.GetTempPath(), $"CreamInstaller-exclusion-{Guid.NewGuid():N}.txt");
        try
        {
            List<string> targets = [path];
            // The file is reached through the given path, while protection software scans the real
            // location, so both are excluded.
            string resolved = path.ResolveFinalPath();
            if (!string.IsNullOrWhiteSpace(resolved) && !resolved.Equals(path, StringComparison.OrdinalIgnoreCase))
                targets.Add(resolved);
            string script = BuildExclusionScript(targets, resultFile);
            ProcessStartInfo startInfo = new()
            {
                FileName = "powershell.exe",
                Arguments = $"-NoProfile -NonInteractive -ExecutionPolicy Bypass -Command \"{script}\"",
                UseShellExecute = false,
                CreateNoWindow = true
            };
            try
            {
                using Process process = Process.Start(startInfo);
            }
            catch (Win32Exception e)
            {
                error = e.NativeErrorCode == ErrorCancelled
                    ? "The request was declined, so no exclusion was added."
                    : e.Message;
                ProgramData.Log.Warn($"[Antivirus] Could not start the exclusion command: {error}");
                return false;
            }

            string result = WaitForResult(resultFile, 120000);
            if (result is null)
            {
                error = "Windows did not confirm the exclusion in time.";
                ProgramData.Log.Warn($"[Antivirus] Timed out waiting for the exclusion result | Path: {path}");
                Report($"Exclusion not confirmed in time: {path}", LogTextBox.Failure);
                return false;
            }

            if (result.StartsWith("EXISTS", StringComparison.OrdinalIgnoreCase))
            {
                // The exclusion is already in place, so nothing had to be changed.
                ProgramData.Log.Info($"[Antivirus] Microsoft Defender exclusion already in place | Path: {path}",
                    LogDestination.Unlocker);
                Report($"Exclusion already in place: {path}", LogTextBox.Warning);
                return true;
            }

            if (!result.StartsWith("OK", StringComparison.OrdinalIgnoreCase))
            {
                error = result.Length > 4 ? result[5..].Trim() : result;
                ProgramData.Log.Warn($"[Antivirus] The exclusion was not added | Path: {path} | Reason: {error}");
                Report($"Microsoft Defender exclusion failed for {path}: {error}", LogTextBox.Failure);
                return false;
            }

            // Defender applies exclusions asynchronously, so the blocked file is not checked here. The caller
            // checks for a missing or unreadable file and redeploys it.
            ProgramData.Log.Info($"[Antivirus] Added a Microsoft Defender exclusion | Path: {path}",
                LogDestination.Unlocker);
            string label = string.Equals(path, blockedFile, StringComparison.OrdinalIgnoreCase) ||
                           string.Equals(blockedFile.ResolveFinalPath(), path, StringComparison.OrdinalIgnoreCase)
                ? "file"
                : "folder";
            Report($"Exclusion added for {label}: {path}", LogTextBox.Success);
            return true;
        }
        catch (Exception e)
        {
            error = e.Message;
            ProgramData.Log.Warn($"[Antivirus] Failed to add a Microsoft Defender exclusion | Path: {path} | {e.Message}");
            Report($"Microsoft Defender exclusion failed for {path}: {e.Message}", LogTextBox.Failure);
            return false;
        }
        finally
        {
            try
            {
                if (File.Exists(resultFile))
                    File.Delete(resultFile);
            }
            catch
            {
                // ignored
            }
        }
    }

    /// <summary>Whether the file exists and can be opened, which fails while protection software blocks it.</summary>
    internal static bool CanReadFile(string path)
    {
        try
        {
            using FileStream stream = File.OpenRead(path);
            return true;
        }
        catch
        {
            return false;
        }
    }

    private static string Normalize(string path) => path?.Trim().TrimEnd('\\', '/');

    private static string Escape(string value) => value.Replace("'", "''");

    /// <summary>Runs a PowerShell command and returns its standard output.</summary>
    private static string RunPowerShell(string script, int timeoutMilliseconds)
    {
        ProcessStartInfo startInfo = new()
        {
            FileName = "powershell.exe",
            Arguments = $"-NoProfile -NonInteractive -ExecutionPolicy Bypass -Command \"{script}\"",
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };
        using Process process = Process.Start(startInfo) ??
                               throw new InvalidOperationException("PowerShell could not be started.");
        Task<string> output = process.StandardOutput.ReadToEndAsync();
        if (!process.WaitForExit(timeoutMilliseconds))
        {
            try
            {
                process.Kill(true);
            }
            catch
            {
                // ignored
            }

            return string.Empty;
        }

        return output.GetAwaiter().GetResult().Trim();
    }

    /// <summary>Waits for the elevated command to write its result file.</summary>
    private static string WaitForResult(string resultFile, int timeoutMilliseconds)
    {
        Stopwatch stopwatch = Stopwatch.StartNew();
        while (stopwatch.ElapsedMilliseconds < timeoutMilliseconds)
        {
            if (File.Exists(resultFile))
                try
                {
                    return File.ReadAllText(resultFile).Trim();
                }
                catch
                {
                    // The file is still being written, so try again.
                }

            Thread.Sleep(250);
        }

        return null;
    }
}
