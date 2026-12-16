namespace IndustrialControls.Avalonia.Controls;

/// <summary>Original CRT03 bitmap alphabet, authored for this project under its MIT license.
/// No system font, external glyph data or LedMatrix font is used.</summary>
internal static class CrtBitmapFont
{
    public const int CellWidth = 8;
    public const int CellHeight = 16;
    // Five-bit masks, eleven raster rows per printable ASCII character, in ASCII order.
    // The string is immutable; only row values are exposed.
    private const string GlyphRows =
        "00000000000" + // ' '
        "44444444044" + // '!'
        "0aaa0000000" + // U+0022
        "00aavaavaa0" + // '#'
        "4fkkge155u4" + // '$'
        "0op122488j3" + // '%'
        "ciik884ilha" + // '&'
        "04480000000" + // U+0027
        "24488888442" + // '('
        "84422222448" + // ')'
        "000alela000" + // '*'
        "00044v44000" + // '+'
        "00000000448" + // ','
        "00000v00000" + // '-'
        "00000000044" + // '.'
        "112224888gg" + // '/'
        "4ahhlllhha4" + // '0'
        "4ck4444444e" + // '1'
        "ehh11248ggv" + // '2'
        "u1111e1111u" + // '3'
        "2266aahv222" + // '4'
        "vggggu1111u" + // '5'
        "68ggguhhhhe" + // '6'
        "v1122244888" + // '7'
        "ehhhhehhhhe" + // '8'
        "ehhhhf11126" + // '9'
        "00044000440" + // ':'
        "00044000448" + // ';'
        "001248g8421" + // '<'
        "000v000v000" + // '='
        "00g8421248g" + // '>'
        "ehh11244044" + // '?'
        "ehhlnllngge" + // '@'
        "ehhhhvhhhhh" + // 'A'
        "uhhhhuhhhhu" + // 'B'
        "ehhggggghhe" + // 'C'
        "uhhhhhhhhhu" + // 'D'
        "vgggguggggv" + // 'E'
        "vgggguggggg" + // 'F'
        "ehhggnhhhhe" + // 'G'
        "hhhhhvhhhhh" + // 'H'
        "e444444444e" + // 'I'
        "72222222iic" + // 'J'
        "hiikkokkiih" + // 'K'
        "ggggggggggv" + // 'L'
        "hrrlllhhhhh" + // 'M'
        "hhpplljjhhh" + // 'N'
        "ehhhhhhhhhe" + // 'O'
        "uhhhhuggggg" + // 'P'
        "ehhhhhhljie" + // 'Q'
        "uhhhhukkiih" + // 'R'
        "ehhgge11hhe" + // 'S'
        "v4444444444" + // 'T'
        "hhhhhhhhhhe" + // 'U'
        "hhhhhhhhaa4" + // 'V'
        "hhhhhhlllra" + // 'W'
        "hhhaa4aahhh" + // 'X'
        "hhhaa444444" + // 'Y'
        "v1122488ggv" + // 'Z'
        "e888888888e" + // '['
        "ggg88422111" + // U+005C
        "e222222222e" + // ']'
        "4aahh000000" + // '^'
        "0000000000v" + // '_'
        "84400000000" + // '`'
        "0000e11fhhf" + // 'a'
        "gggguhhhhhu" + // 'b'
        "0000ehggghe" + // 'c'
        "1111fhhhhhf" + // 'd'
        "0000ehhvgge" + // 'e'
        "68988u88888" + // 'f'
        "00fhhhhhf1e" + // 'g'
        "gggguhhhhhh" + // 'h'
        "0400c44444e" + // 'i'
        "20006222222" + // 'j'
        "gggghikokih" + // 'k'
        "c444444444e" + // 'l'
        "0000qlllllh" + // 'm'
        "0000uhhhhhh" + // 'n'
        "0000ehhhhhe" + // 'o'
        "00uhhhhhugg" + // 'p'
        "00fhhhhhf11" + // 'q'
        "0000bkggggg" + // 'r'
        "0000fgge11u" + // 's'
        "0888u888886" + // 't'
        "0000hhhhhhf" + // 'u'
        "0000hhhhaa4" + // 'v'
        "0000hhlllla" + // 'w'
        "0000hha4ahh" + // 'x'
        "00hhhhhhf1e" + // 'y'
        "0000v1248gv" + // 'z'
        "24488o88442" + // '{'
        "44444444444" + // '|'
        "84422322448" + // '}'
        "00000dii000"; // '~'

    // Baseline at row 12, with two extra rows for descenders.
    public static byte GetRowMask(char character, int row)
    {
        if ((uint)row >= CellHeight) throw new ArgumentOutOfRangeException(nameof(row));
        if (character is < ' ' or > '~') return CrtBorders.Row(character, row);
        if (character is 'g' or 'p' or 'q' or 'y') row -= 2;
        if (character == 'j' && row >= 13) return row switch { 13 => 0x48, 14 => 0x30, _ => 0 };
        if (row is < 2 or > 12) return 0;
        char value = GlyphRows[(character - ' ') * 11 + row - 2];
        int bits = value <= '9' ? value - '0' : value - 'a' + 10;
        // Bits 7..0 correspond to columns 0..7; ink occupies columns 1..5.
        return (byte)(bits << 2);
    }
}
