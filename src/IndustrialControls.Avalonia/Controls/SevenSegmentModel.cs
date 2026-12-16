using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia;

namespace IndustrialControls.Avalonia.Controls;

// Bit order: a (top), b (upper right), c (lower right), d (bottom),
// e (lower left), f (upper left), g (middle).
internal enum SevenSegmentState { Numeric, Invalid, Overflow, Missing, Placeholder }
internal readonly record struct SevenSegmentGlyph(byte Mask, bool DecimalPoint = false, bool PositiveSign = false);
internal sealed record SevenSegmentFrame(SevenSegmentState State, SevenSegmentGlyph[] Glyphs,
    string Unit);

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
        // A blank numeric layer is also used beneath PID/knob matrix diagnostics.
        if (string.IsNullOrWhiteSpace(number))
            return new(SevenSegmentState.Missing, [], actualUnit);
        var invariant = CultureInfo.InvariantCulture.NumberFormat;
        if (number == "Err" || number == invariant.NaNSymbol || number == invariant.PositiveInfinitySymbol ||
            number == invariant.NegativeInfinitySymbol)
            return new(SevenSegmentState.Invalid, Status("Err"), actualUnit);
        if (number == "OF")
            return new(SevenSegmentState.Overflow, Status("OF"), actualUnit);

        var glyphs = new List<SevenSegmentGlyph>();
        var padding = number.AsSpan().IndexOfAnyExcept(' ');
        var seenDigit = false;
        var placeholder = false;
        var seenDot = false;
        for (var i = 0; i < number.Length; i++)
        {
            var c = number[i];
            if (c is >= '0' and <= '9')
            {
                seenDigit = true;
                glyphs.Add(new(Mask(c)));
            }
            else if (i < padding && char.IsAsciiDigit(number[padding]))
            {
                // Preserve leading blank cells in fixed-width numeric displays.
                glyphs.Add(new(Mask(c)));
            }
            else if (c == '+' && i == 0 && number.Length > 1 && char.IsAsciiDigit(number[1]))
            {
                // A dedicated sign cell, not a fictitious eighth bar on every digit.
                glyphs.Add(new(Mask('-'), PositiveSign: true));
            }
            else if (c == '-')
            {
                placeholder |= i != 0;
                glyphs.Add(new(Mask(c)));
            }
            else if (c == '.' && i > 0 && char.IsAsciiDigit(number[i - 1]) && !seenDot && i < number.Length - 1)
            {
                seenDot = true;
                glyphs[^1] = glyphs[^1] with { DecimalPoint = true };
            }
            else
                return new(SevenSegmentState.Invalid, Status("Err"), actualUnit);
        }
        if (number[0] == '+' && placeholder)
            return new(SevenSegmentState.Invalid, Status("Err"), actualUnit);
        if (limit && number.Length > digits)
            return new(SevenSegmentState.Overflow, Status("OF"), actualUnit);
        return new(placeholder || !seenDigit ? SevenSegmentState.Placeholder : SevenSegmentState.Numeric,
            glyphs.ToArray(), actualUnit);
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

    // Dedicated plus sign: one connected polygon, with the same beveled
    // horizontal bar as the minus and a centered vertical stem. No alpha overlap.
    internal static Point[] PositivePolygon(double thickness)
    {
        var h = Width * thickness / 2;
        return [new(6,42), new(6+h,42-h), new(24-h,42-h), new(24-h,28),
            new(24,22), new(24+h,28), new(24+h,42-h), new(42-h,42-h),
            new(42,42), new(42-h,42+h), new(24+h,42+h), new(24+h,56),
            new(24,62), new(24-h,56), new(24-h,42+h), new(6+h,42+h)];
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
