using System.Text;

namespace ArmaExtensionTool.Helpers;

public readonly ref struct OutputBuilder(nint OutputPtr, int OutputSize)
{
    public unsafe readonly byte* BytePtr => (byte*)OutputPtr;
    public unsafe readonly Span<byte> Span => new(BytePtr, OutputSize);
    public readonly int Size => OutputSize;

    public readonly bool TryWrite(ReadOnlySpan<char> input)
    {
        if (OutputSize < input.Length)
            return false;

        //- Clear Output Buffer
        Span.Clear();

        var written = Encoding.UTF8.GetBytes(input, Span);
        return written > 0;
    }
    public readonly void Write(ReadOnlySpan<byte> input)
    {
        if (OutputSize < input.Length)
            throw new OverflowException($"Cannot output input of length {input.Length}. Buffer size is only {Size} bytes.");

        //- Clear Output Buffer
        if (!Span.IsEmpty)
            Span.Clear();

        input.CopyTo(Span);
    }
}
