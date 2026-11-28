namespace ArmaExtension.NET.Helpers;

public readonly ref struct InputPtrParser(nint InputPtr)
{
    private unsafe readonly byte* BytePtr => (byte*)InputPtr;
    public unsafe readonly ReadOnlySpan<byte> AsSpan()
    {
        if (BytePtr == null) return [];

        byte* end = BytePtr;
        while (*end != 0)
        {
            end++;
        }

        int length = (int)(end - BytePtr);
        return new(BytePtr, length);
    }
}
