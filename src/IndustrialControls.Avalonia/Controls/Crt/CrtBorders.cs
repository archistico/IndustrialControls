namespace IndustrialControls.Avalonia.Controls;

/// <summary>Box drawing repertoire of CP437, addressed by Unicode code point.</summary>
internal static class CrtBorders
{
    internal const string Characters = "─│┌┐└┘├┤┬┴┼═║╔╗╚╝╠╣╦╩╬╒╕╘╛╞╡╤╧╪╓╖╙╜╟╢╥╨╫";
    private static readonly byte[][] Masks = Characters.Select(Build).ToArray();

    internal static bool Supports(char c) => c is >= ' ' and <= '~' || Characters.Contains(c);

    internal static byte Row(char c, int row)
    {
        int index = Characters.IndexOf(c);
        if (index < 0) throw new ArgumentOutOfRangeException(nameof(c));
        return Masks[index][row];
    }

    private static byte[] Build(char c)
    {
        int index = Characters.IndexOf(c);
        int shape = index switch { < 11 => index, < 22 => index - 11, < 31 => index - 20, _ => index - 29 };
        bool left = shape is 0 or 3 or 5 or 7 or 8 or 9 or 10;
        bool right = shape is 0 or 2 or 4 or 6 or 8 or 9 or 10;
        bool up = shape is 1 or 4 or 5 or 6 or 7 or 9 or 10;
        bool down = shape is 1 or 2 or 3 or 6 or 7 or 8 or 10;
        int dx = index is >= 11 and < 22 or >= 31 ? 1 : 0;
        int dy = index is >= 11 and < 31 ? 1 : 0;
        var rows = new byte[16];
        void Line(int x1, int y1, int x2, int y2)
        {
            for (int y = y1; y <= y2; y++)
            for (int x = x1; x <= x2; x++)
                rows[y] |= (byte)(128 >> x);
        }
        // Connect each quadrant independently so double strokes stay separated at junctions.
        foreach (int sx in new[] { -1, 1 })
        foreach (int sy in new[] { -1, 1 })
        {
            bool horizontal = sx < 0 ? left : right;
            bool vertical = sy < 0 ? up : down;
            int x = 3 + sx * dx, y = 7 + sy * dy;
            if (horizontal)
            {
                int end = vertical ? x : 3 - sx * dx;
                Line(sx < 0 ? 0 : end, y, sx < 0 ? end : 7, y);
            }
            if (vertical)
            {
                int end = horizontal ? y : 7 - sy * dy;
                Line(x, sy < 0 ? 0 : end, x, sy < 0 ? end : 15);
            }
        }
        return rows;
    }
}
