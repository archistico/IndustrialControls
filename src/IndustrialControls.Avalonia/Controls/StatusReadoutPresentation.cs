namespace IndustrialControls.Avalonia.Controls;

// Presentation only: never replace an unsupported host label or silently truncate a reason.
internal static class StatusReadoutPresentation
{
    internal static bool Fits(string? text, int cells) => text is not null && text.Length <= cells &&
        text.All(c => !char.IsControl(c) && (c == '?' || LedMatrixFont.Glyph(c) != LedMatrixFont.Glyph('?')));

    internal static string Pad(string? text, int cells) => Fits(text, cells) ? text!.PadRight(cells) : string.Empty;

    private static string[] DetailLines(string? text)
    {
        var parts = (text ?? "").Split(" | ", StringSplitOptions.None);
        if (parts.Length != 5) return [];
        var counts = parts[0] + " " + parts[1].Replace("BLOCK ", "BLK ");
        // Three-digit counts must fit the first 16 cells at the minimum horizontal width.
        if (counts.Length > 16) counts = counts.Replace("OK ", "OK").Replace("BLK ", "BLK");
        var quality = parts[2].Replace("UNKNOWN ", "UNK ") + " " + parts[3].Replace("BYPASS ", "BYP ");
        return [counts, quality, parts[4]];
    }

    internal static bool DetailFits(string? text)
    {
        var lines = DetailLines(text);
        return lines.Length == 3 && Fits(lines[0], 16) && Fits(lines[1], 16) && Fits(lines[2], 12);
    }

    internal static string Detail(string? text, int row)
    {
        var lines = DetailLines(text);
        return lines.Length == 3 ? lines[row] : string.Empty;
    }
}
