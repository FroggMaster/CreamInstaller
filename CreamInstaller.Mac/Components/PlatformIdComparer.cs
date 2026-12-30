using System;
using System.Collections;
using System.Collections.Generic;

namespace CreamInstaller.Components;

internal static class PlatformIdComparer
{
    private static StringComparer stringComparer;

    internal static StringComparer String => stringComparer ??= new();
}

internal sealed class StringComparer : IComparer<string>
{
    public int Compare(string a, string b)
        => !int.TryParse(a, out _) && !int.TryParse(b, out _)
            ? string.Compare(a, b, StringComparison.Ordinal)
            : !int.TryParse(a, out int A)
                ? 1
                : !int.TryParse(b, out int B)
                    ? -1
                    : A > B
                        ? 1
                        : A < B
                            ? -1
                            : 0;
}


internal sealed class SelectionComparer : IComparer<Selection>
{
    public int Compare(Selection a, Selection b)
        => a is null ? 1 : b is null ? -1 : ((int)a.Platform).CompareTo((int)b.Platform);
}
