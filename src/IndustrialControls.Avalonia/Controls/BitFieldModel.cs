using System.Globalization;
using System.Text;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Visual order; bit indices always refer to the original unsigned register.</summary>
public enum BitFieldOrder { MsbFirst, LsbFirst }

/// <summary>Logical reading, independent of the raw bit when its validity is unknown.</summary>
public enum BitFieldState { Off, On, Unknown }

/// <summary>One read-only bit in display order.</summary>
public readonly record struct BitFieldReading(int Index, BitFieldState State, string Label);

internal static class BitFieldModel
{
    internal static ulong Mask(int count) => count == 64 ? ulong.MaxValue : (1UL << count) - 1;

    internal static IReadOnlyList<BitFieldReading> Read(ulong value, ulong validity, int count, BitFieldOrder order, string? labels)
    {
        var names = (labels ?? string.Empty).Split('|');
        var bits = new BitFieldReading[count];
        for (var i = 0; i < count; i++)
        {
            var index = order == BitFieldOrder.MsbFirst ? count - 1 - i : i;
            var mask = 1UL << index;
            var state = (validity & mask) == 0 ? BitFieldState.Unknown : (value & mask) != 0 ? BitFieldState.On : BitFieldState.Off;
            bits[i] = new(index, state, index < names.Length ? names[index].Trim() : string.Empty);
        }
        return Array.AsReadOnly(bits);
    }

    internal static string RawHex(ulong value, int count) => "0x" + (value & Mask(count)).ToString($"X{(count + 3) / 4}", CultureInfo.InvariantCulture);

    internal static string Hex(ulong value, ulong validity, int count)
    {
        var result = new StringBuilder("0x");
        for (var digit = (count - 1) / 4; digit >= 0; digit--)
        {
            var mask = (15UL << (digit * 4)) & Mask(count);
            result.Append((validity & mask) != mask ? '?' : "0123456789ABCDEF"[(int)((value & mask) >> (digit * 4))]);
        }
        return result.ToString();
    }

    internal static string Binary(IReadOnlyList<BitFieldReading> readings) => new(readings.OrderByDescending(r => r.Index)
        .Select(r => Symbol(r.State)).ToArray());

    internal static char Symbol(BitFieldState state) => state switch { BitFieldState.On => '1', BitFieldState.Off => '0', _ => '?' };
}
