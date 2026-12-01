namespace WriteOff.Core.Materials;

/// <summary>A colour as red, green and blue bytes. The data files write it as <c>#rrggbb</c>.</summary>
public readonly record struct Rgb(byte R, byte G, byte B)
{
    private const int HexLength = 7;

    /// <summary>The colour <paramref name="text"/> writes as <c>#rrggbb</c>, or null when it is not one.</summary>
    public static Rgb? Parse(string? text)
    {
        if (text is not { Length: HexLength } || text[0] != '#' || !text.Skip(1).All(Uri.IsHexDigit))
        {
            return null;
        }

        var value = Convert.ToInt32(text[1..], 16);
        return new Rgb(Byte(value, 16), Byte(value, 8), Byte(value, 0));
    }

    private static byte Byte(int value, int shift) => (byte)((value >> shift) & 0xFF);
}
