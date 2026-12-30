using System;
using System.Globalization;
using System.Text;

namespace CreamInstaller.Utility;

internal static class ExceptionHandler
{
    internal static string FormatException(this Exception e)
    {
        StringBuilder output = new();
        int stackDepth = 0;
        while (e is not null)
        {
            if (stackDepth > 10)
                break;
            if (output.Length > 0)
                _ = output.Append("\n\n");
            string[] stackTrace = e.StackTrace?.Split('\n');
            if (stackTrace is not null && stackTrace.Length > 0)
            {
                _ = output.Append(CultureInfo.CurrentCulture, $"[{e.HResult & 0x0000FFFF}] {e.GetType()}: {e.Message}");
                foreach (string line in stackTrace)
                {
                    int atNum = line.IndexOf("at ", StringComparison.Ordinal);
                    int inNum = line.IndexOf("in ", StringComparison.Ordinal);
                    int ciNum = Math.Max(line.LastIndexOf(@"CreamInstaller\", StringComparison.Ordinal), line.LastIndexOf("CreamInstaller/", StringComparison.Ordinal));
                    int lineNum = line.LastIndexOf(":line ", StringComparison.Ordinal);
                    if (atNum != -1)
                        _ = output.Append("\n    " + (inNum != -1 ? line[atNum..(inNum - 1)] : line[atNum..]) +
                                          (inNum != -1
                                              ? "\n        " + (ciNum != -1
                                                  ? "in " + (lineNum != -1
                                                      ? line[ciNum..lineNum] + "\n            on " +
                                                        line[(lineNum + 1)..]
                                                      : line[ciNum..])
                                                  : line[inNum..])
                                              : null));
                }
            }

            e = e.InnerException;
            stackDepth++;
        }

        return output.ToString();
    }

    internal static bool HandleException(this Exception e, object form = null, string caption = null,
        string acceptButtonText = "Retry",
        string cancelButtonText = "Cancel")
    {
        caption ??= Program.Name + " encountered an exception";
        string outputString = e.FormatException();
        if (string.IsNullOrWhiteSpace(outputString))
            outputString = e?.ToString() ?? "Unknown exception";
        return Program.Dialog?.Invoke(new DialogRequest(null, outputString, e, caption, acceptButtonText, cancelButtonText)) ?? false;
    }

    internal static void HandleFatalException(this Exception e)
    {
        e.HandleException(caption: Program.Name + " encountered a fatal exception", acceptButtonText: "OK",
            cancelButtonText: null);
        Program.ShutdownRequested = true;
    }
}

public class CustomMessageException : Exception
{
    public CustomMessageException(string message) : base(message) => Message = message;

    public override string Message { get; }

    public override string ToString() => Message;
}
