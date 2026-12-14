using System;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Bounded single-line layout shared by static and scrolling dot displays.</summary>
internal readonly record struct LedMatrixLayout(int Cells, int Columns, int Rows, int Spacing,
    int GridColumns, double Pitch, bool IsTruncated)
{
    internal const int MaximumCells = 200;
    internal const double NominalPitch = 3.2;

    internal static int ContentColumns(int cells, int columns, int spacing) =>
        cells * columns + Math.Max(0, cells - 1) * spacing;

    // Display windows keep the reference 7x9 pitch even for a long message.
    internal static LedMatrixLayout CreateStandard(int length, int spacing, double width, double height)
    {
        const int columns = 7, rows = 9;
        if (!double.IsFinite(width) || !double.IsFinite(height) ||
            height < rows * NominalPitch || width < columns * NominalPitch)
            return default;

        spacing = Math.Clamp(spacing, 0, 8);
        var limit = ContentColumns(MaximumCells, columns, spacing);
        var grid = (int)Math.Min(limit, Math.Floor(width / NominalPitch + 1e-9));
        var capacity = (grid + spacing) / (columns + spacing);
        var cells = Math.Clamp(length, 1, capacity);
        return new(cells, columns, rows, spacing, grid, NominalPitch, length > cells);
    }

    internal char CharacterAt(string text, int cell)
    {
        if (IsTruncated && cell >= Math.Max(0, Cells - 3)) return '.';
        return cell < text.Length ? text[cell] : ' ';
    }
}
