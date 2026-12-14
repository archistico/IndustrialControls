using System;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Industrial90 5×7 dot alphabet with selected technical lowercase glyphs. Bit 4 of each row is the leftmost diode.</summary>
internal static class LedMatrixFont
{
    internal const int BaseColumns = 5;
    internal const int BaseRows = 7;

    internal static ulong Glyph(char character)
    {
        // Preserve engineering symbols and normalize common typographic aliases.
        character = character switch
        {
            // These SI letters have their own masks; retain legacy uppercase aliases elsewhere.
            'm' or 'k' or 'n' or 's' or 'h' => character,
            'μ' or 'µ' => 'µ',
            'ω' => 'Ω',
            'δ' => 'Δ',
            '–' or '—' or '−' => '-',
            '‘' or '’' => '\'',
            '“' or '”' => '"',
            ' ' or '\t' or '\r' or '\n' => ' ',
            _ => char.ToUpperInvariant(character)
        };
        return character switch
        {
            'A' => 0x4631FC62EUL, // 0E 11 11 1F 11 11 11
            'B' => 0x7A31F463EUL, // 1E 11 11 1E 11 11 1E
            'C' => 0x3A308422EUL, // 0E 11 10 10 10 11 0E
            'D' => 0x7A318C63EUL, // 1E 11 11 11 11 11 1E
            'E' => 0x7E10F421FUL, // 1F 10 10 1E 10 10 1F
            'F' => 0x4210F421FUL, // 1F 10 10 1E 10 10 10
            'G' => 0x3E31BC22EUL, // 0E 11 10 17 11 11 0F
            'H' => 0x4631FC631UL, // 11 11 11 1F 11 11 11
            'I' => 0x38842108EUL, // 0E 04 04 04 04 04 0E
            'J' => 0x324210847UL, // 07 02 02 02 02 12 0C
            'K' => 0x4654C5251UL, // 11 12 14 18 14 12 11
            'L' => 0x7E1084210UL, // 10 10 10 10 10 10 1F
            'M' => 0x4631AD771UL, // 11 1B 15 15 11 11 11
            'N' => 0x46319D731UL, // 11 19 15 13 11 11 11
            'O' => 0x3A318C62EUL, // 0E 11 11 11 11 11 0E
            'P' => 0x4210F463EUL, // 1E 11 11 1E 10 10 10
            'Q' => 0x36558C62EUL, // 0E 11 11 11 15 12 0D
            'R' => 0x4654F463EUL, // 1E 11 11 1E 14 12 11
            'S' => 0x78217420FUL, // 0F 10 10 0E 01 01 1E
            'T' => 0x10842109FUL, // 1F 04 04 04 04 04 04
            'U' => 0x3A318C631UL, // 11 11 11 11 11 11 0E
            'V' => 0x11518C631UL, // 11 11 11 11 11 0A 04
            'W' => 0x4775AC631UL, // 11 11 11 15 15 1B 11
            'X' => 0x462A22A31UL, // 11 11 0A 04 0A 11 11
            'Y' => 0x108422A31UL, // 11 11 0A 04 04 04 04
            'Z' => 0x7E082083FUL, // 1F 01 02 04 08 10 1F
            '0' => 0x3A39ACE2EUL, // 0E 11 13 15 19 11 0E
            '1' => 0x388421184UL, // 04 0C 04 04 04 04 0E
            '2' => 0x7D041062EUL, // 0E 11 01 02 04 08 1F
            '3' => 0x78217043EUL, // 1E 01 01 0E 01 01 1E
            '4' => 0x085F928C2UL, // 02 06 0A 12 1F 02 02
            '5' => 0x7821F421FUL, // 1F 10 10 1E 01 01 1E
            '6' => 0x3A31F420EUL, // 0E 10 10 1E 11 11 0E
            '7' => 0x21082083FUL, // 1F 01 02 04 08 08 08
            '8' => 0x3A317462EUL, // 0E 11 11 0E 11 11 0E
            '9' => 0x38217C62EUL, // 0E 11 11 0F 01 01 0E
            ' ' => 0x000000000UL, // SPACE
            '!' => 0x100421084UL, // 04 04 04 04 04 00 04
            '"' => 0x00000294AUL, // 0A 0A 0A 00 00 00 00
            '#' => 0x295F57D4AUL, // 0A 0A 1F 0A 1F 0A 0A
            '$' => 0x13C5751E4UL, // 04 0F 14 0E 05 1E 04
            '%' => 0x4E6820B39UL, // 19 19 02 04 08 13 13
            '&' => 0x36554524CUL, // 0C 12 14 08 15 12 0D
            '\'' => 0x000002084UL, // 04 04 08 00 00 00 00
            '(' => 0x088842082UL, // 02 04 08 08 08 04 02
            ')' => 0x208210888UL, // 08 04 02 02 02 04 08
            '*' => 0x02AEFBAA0UL, // 00 15 0E 1F 0E 15 00
            '+' => 0x0084F9080UL, // 00 04 04 1F 04 04 00
            ',' => 0x208000000UL, // 00 00 00 00 00 04 08
            '-' => 0x0000F8000UL, // 00 00 00 1F 00 00 00
            '.' => 0x100000000UL, // 00 00 00 00 00 00 04
            '/' => 0x420820821UL, // 01 01 02 04 08 10 10
            ':' => 0x008401080UL, // 00 04 04 00 04 04 00
            ';' => 0x208401080UL, // 00 04 04 00 04 04 08
            '<' => 0x044441041UL, // 01 02 04 08 04 02 01
            '=' => 0x001F07C00UL, // 00 00 1F 00 1F 00 00
            '>' => 0x410411110UL, // 10 08 04 02 04 08 10
            '?' => 0x10041062EUL, // 0E 11 01 02 04 00 04
            '@' => 0x3A17ADE2EUL, // 0E 11 17 15 17 10 0E
            '[' => 0x39084210EUL, // 0E 08 08 08 08 08 0E
            '\\' => 0x042222210UL, // 10 10 08 04 02 01 01
            ']' => 0x38421084EUL, // 0E 02 02 02 02 02 0E
            '^' => 0x000004544UL, // 04 0A 11 00 00 00 00
            '_' => 0x7C0000000UL, // 00 00 00 00 00 00 1F
            '`' => 0x000000888UL, // 08 04 02 00 00 00 00
            '{' => 0x0C8441083UL, // 03 04 04 08 04 04 03
            '|' => 0x108421084UL, // 04 04 04 04 04 04 04
            '}' => 0x608411098UL, // 18 04 04 02 04 04 18
            '~' => 0x0000B2400UL, // 00 00 09 16 00 00 00
            '°' => 0x000032526UL, // 06 09 09 06 00 00 00
            '±' => 0x7C0427C84UL, // 04 04 1F 04 04 00 1F
            '×' => 0x022A22A20UL, // 00 11 0A 04 0A 11 00
            '÷' => 0x0080F8080UL, // 00 04 00 1F 00 04 00
            'Ω' => 0x6D4A8C62EUL, // 0E 11 11 11 0A 0A 1B
            'µ' => 0x43D18C400UL, // 00 00 11 11 11 1E 10
            'Δ' => 0x7E3152884UL, // 04 04 0A 0A 11 11 1F
            '←' => 0x0088FA080UL, // 00 04 08 1F 08 04 00
            '→' => 0x0082F8880UL, // 00 04 02 1F 02 04 00
            '↑' => 0x1084255C4UL, // 04 0E 15 04 04 04 04
            '↓' => 0x11D521084UL, // 04 04 04 04 15 0E 04
            '≤' => 0x7C0222082UL, // 02 04 08 04 02 00 1F
            '≥' => 0x7C0820888UL, // 08 04 02 04 08 00 1F
            '≠' => 0x411F27C41UL, // 01 02 1F 04 1F 08 10
            'À' => 0x463F8B888UL, // 08 04 0E 11 1F 11 11
            'È' => 0x7E1E87C88UL, // 08 04 1F 10 1E 10 1F
            'É' => 0x7E1E87C82UL, // 02 04 1F 10 1E 10 1F
            'Ì' => 0x388423888UL, // 08 04 0E 04 04 04 0E
            'Ò' => 0x3A318B888UL, // 08 04 0E 11 11 11 0E
            'Ù' => 0x3A318C488UL, // 08 04 11 11 11 11 0E
            'm' => 0x56B5AE800UL, // 00 00 1A 15 15 15 15
            'k' => 0x4A98A4A10UL, // 10 10 12 14 18 14 12
            'n' => 0x46318F800UL, // 00 00 1E 11 11 11 11
            's' => 0x782E83C00UL, // 00 00 0F 10 0E 01 1E
            'h' => 0x46318FA10UL, // 10 10 1E 11 11 11 11
            '²' => 0x000E4384EUL, // 0E 02 0E 08 0E 00 00
            '³' => 0x000E1384EUL, // 0E 02 0E 02 0E 00 00
            '‰' => 0x6F6820B38UL, // 18 19 02 04 08 1B 1B
            '€' => 0x1D1E47907UL, // 07 08 1E 08 1E 08 07
            _ => 0x10041062EUL // unsupported character: visible question mark
        };
    }

    internal static int Columns(LedMatrixSize size) => size == LedMatrixSize.Font7x9 ? 7 : BaseColumns;
    internal static int Rows(LedMatrixSize size) => size == LedMatrixSize.Font7x9 ? 9 : BaseRows;

    internal static bool IsLit(ulong glyph, LedMatrixSize size, int column, int row)
    {
        // 7×9 is a compatibility cell with a one-diode unlit border around the same 5×7 glyph.
        var inset = size == LedMatrixSize.Font7x9 ? 1 : 0;
        column -= inset;
        row -= inset;
        return column is >= 0 and < BaseColumns && row is >= 0 and < BaseRows &&
            (glyph & (1UL << (row * BaseColumns + BaseColumns - 1 - column))) != 0;
    }
}
