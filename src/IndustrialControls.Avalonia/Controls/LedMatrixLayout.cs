using System;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Bounded single-line layout shared by static and scrolling dot displays.</summary>
internal readonly record struct LedMatrixLayout(int Cells, int Columns, int Rows, int Spacing,
    int GridColumns, double Pitch, bool IsTruncated)
{
    internal const int MaximumCells = 200;
    internal const double NominalPitch = 3.2;
    internal const double MinimumPitch = 1.5;

    internal static int ContentColumns(int cells, int columns, int spacing) =>
        cells * columns + Math.Max(0, cells - 1) * spacing;

    // Fit whole glyphs at the height-limited pitch, before text length can shrink the dots.
    internal static int FitCells(LedMatrixSize size, int spacing, double width, double height)
    {
        var layout = Create(1, size, spacing, width, height);
        if (layout.Cells == 0) return 0;
        return (layout.GridColumns + layout.Spacing) / (layout.Columns + layout.Spacing);
    }

    internal static LedMatrixLayout Create(int length, LedMatrixSize size, int spacing, double width, double height)
    {
        if (!double.IsFinite(width) || !double.IsFinite(height) || width <= 0 || height <= 0)
            return default;
        var columns = LedMatrixFont.Columns(size);
        var rows = LedMatrixFont.Rows(size);
        spacing = Math.Clamp(spacing, 0, 8);
        var requested = Math.Clamp(length, 1, MaximumCells);
        var heightPitch = Math.Min(NominalPitch, height / rows);
        if (heightPitch < MinimumPitch || width / columns < MinimumPitch)
            return default;
        var pitch = Math.Min(heightPitch, width / ContentColumns(requested, columns, spacing));
        var cells = requested;
        if (pitch < MinimumPitch)
        {
            pitch = MinimumPitch;
            cells = Math.Min(requested, (int)Math.Min(MaximumCells,
                Math.Floor((width / pitch + spacing) / (columns + spacing))));
        }
        if (cells <= 0) return default;
        // Draw the physical unlit grid across the panel, including inter-character columns.
        var maximumColumns = ContentColumns(MaximumCells, columns, spacing);
        var gridColumns = (int)Math.Min(maximumColumns, Math.Floor(width / pitch));
        // Division can round an exact column boundary down (e.g. 534.4 / 3.2).
        if (gridColumns < maximumColumns && (gridColumns + 1) * pitch <= width)
            gridColumns++;
        gridColumns = Math.Max(ContentColumns(cells, columns, spacing), gridColumns);
        return new(cells, columns, rows, spacing, gridColumns, pitch, length > cells);
    }

    internal char CharacterAt(string text, int cell)
    {
        if (IsTruncated && cell >= Math.Max(0, Cells - 3)) return '.';
        return cell < text.Length ? text[cell] : ' ';
    }
}
