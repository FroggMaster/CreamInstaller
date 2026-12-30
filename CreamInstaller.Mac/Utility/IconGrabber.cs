using System;
using System.IO;
using Avalonia.Media.Imaging;

namespace CreamInstaller.Utility;

internal static class IconGrabber
{
    internal const string SteamAppImagesPath =
        "https://cdn.cloudflare.steamstatic.com/steamcommunity/public/images/apps/";

    private const string GoogleFaviconsApiUrl = "https://www.google.com/s2/favicons";

    internal static string GetDomainFaviconUrl(string domain, int size = 16) =>
        GoogleFaviconsApiUrl + $"?domain={domain}&sz={size}";

    internal static Bitmap GetFileIconImage(this string path) =>
        path.FileExists() ? MacIcon.TryGetFileIcon(path) : null;

    internal static Bitmap GetNotepadImage() => GetFileIconImage(Diagnostics.GetNotepadPath());

    internal static Bitmap GetCommandPromptImage() => GetFileIconImage("/System/Applications/Utilities/Terminal.app");

    internal static Bitmap GetFileExplorerImage() => GetFileIconImage("/System/Library/CoreServices/Finder.app");
}

/// <summary>Minimal macOS app/file icon via `sips`-free path: uses NSWorkspace through a tiny helper is overkill;
/// we return null and let the UI fall back to text labels (matching Windows behaviour when no icon exists).</summary>
internal static class MacIcon
{
    internal static Bitmap TryGetFileIcon(string path)
    {
        // Best-effort: only .app bundles have a Contents/Resources icon we can cheaply surface.
        try
        {
            string dir = Directory.Exists(path) ? path : Path.GetDirectoryName(path);
            if (dir is null) return null;
            if (path.EndsWith(".app", StringComparison.OrdinalIgnoreCase))
            {
                string icns = Path.Combine(path, "Contents", "Resources", Path.GetFileNameWithoutExtension(path) + ".icns");
                if (File.Exists(icns))
                    return new Bitmap(icns); // AvaloniaBitmap can't decode .icns; will throw -> caught
            }
        }
        catch { /* fall through */ }
        return null;
    }
}
