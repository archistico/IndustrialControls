using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia;

namespace IndustrialControls.Avalonia.Controls;

// Bit order: a (top), b (upper right), c (lower right), d (bottom),
// e (lower left), f (upper left), g (middle).
internal enum SevenSegmentState { Numeric, Invalid, Overflow, LegacyText }
internal readonly record struct SevenSegmentGlyph(byte Mask, bool DecimalPoint = false);
internal sealed record SevenSegmentFrame(SevenSegmentState State, SevenSegmentGlyph[] Glyphs,
    string Unit, string FallbackText);

internal static class SevenSegmentModel
{
    internal const double Width = 48;
    internal const double Height = 84;
    internal const double DotWidth = 10;

    internal static byte Mask(char c) => c switch
    {
        '0' or 'O' => 0x3f, '1' => 0x06, '2' => 0x5b, '3' => 0x4f,
        '4' => 0x66, '5' => 0x6d, '6' => 0x7d, '7' => 0x07,
        '8' => 0x7f, '9' => 0x6f, '-' => 0x40, ' ' => 0,
        'E' => 0x79, 'r' => 0x50, 'F' => 0x71,
        _ => throw new ArgumentOutOfRangeException(nameof(c))
    };

    internal static SevenSegmentFrame Create(string? text, string? unit, int digits, bool limit)
    {
        text ??= string.Empty;
        unit ??= string.Empty;
        var number = text;
        var actualUnit = string.Empty;
        if (unit.Length > 0 && text.EndsWith(" " + unit, StringComparison.Ordinal))
        {
            number = text[..^(unit.Length + 1)];
            actualUnit = unit;
        }
        var invariant = CultureInfo.InvariantCulture.NumberFormat;
        if (number == invariant.NaNSymbol || number == invariant.PositiveInfinitySymbol ||
            number == invariant.NegativeInfinitySymbol)
            return new(SevenSegmentState.Invalid, Status("Err"), actualUnit, string.Empty);

        var glyphs = new List<SevenSegmentGlyph>();
        var seenDigit = false;
        var seenDot = false;
        for (var i = 0; i < number.Length; i++)
        {
            var c = number[i];
            if (c is >= '0' and <= '9')
            {
                seenDigit = true;
                glyphs.Add(new(Mask(c)));
            }
            else if (c == '-' && i == 0)
                glyphs.Add(new(Mask(c)));
            else if (c == '.' && seenDigit && !seenDot && i < number.Length - 1)
            {
                seenDot = true;
                glyphs[^1] = glyphs[^1] with { DecimalPoint = true };
            }
            else
                return new(SevenSegmentState.LegacyText, [], string.Empty, text);
        }
        if (!seenDigit) return new(SevenSegmentState.LegacyText, [], string.Empty, text);
        if (limit && number.Length > digits)
            return new(SevenSegmentState.Overflow, Status("OF"), actualUnit, string.Empty);
        return new(SevenSegmentState.Numeric, glyphs.ToArray(), actualUnit, string.Empty);
    }

    private static SevenSegmentGlyph[] Status(string message) =>
        Array.ConvertAll(message.ToCharArray(), c => new SevenSegmentGlyph(Mask(c)));

    internal static double CellWidth(double slant, bool dot) => Width + Height * slant + (dot ? DotWidth : 0);
    internal static double Gap(int spacing) => 4 + 2 * spacing;
    internal static double ContentWidth(SevenSegmentGlyph[] glyphs, double slant, int spacing)
    {
        double width = 0;
        foreach (var glyph in glyphs) width += CellWidth(slant, glyph.DecimalPoint);
        return width + Math.Max(0, glyphs.Length - 1) * Gap(spacing);
    }

    // All coordinates are in the unscaled 48 × 84 digit box. Beveled ends
    // remain separated at the maximum supported bar thickness.
    internal static Point[][] Polygons(double thickness)
    {
        var h = Width * thickness / 2;
        var offset = h + 2;
        Point[] Horizontal(double y) =>
            [new(6, y), new(6+h, y-h), new(42-h, y-h), new(42, y), new(42-h, y+h), new(6+h, y+h)];
        Point[] Vertical(double x, double top, double bottom) =>
            [new(x, top), new(x+h, top+h), new(x+h, bottom-h), new(x, bottom), new(x-h, bottom-h), new(x-h, top+h)];
        return [Horizontal(6), Vertical(42, 6+offset, 42-offset), Vertical(42, 42+offset, 78-offset),
            Horizontal(78), Vertical(6, 42+offset, 78-offset), Vertical(6, 6+offset, 42-offset), Horizontal(42)];
    }
}
