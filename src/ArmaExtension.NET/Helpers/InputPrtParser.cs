namespace ArmaExtension.NET.Helpers;

/// <summary>
/// Represents a parser for raw string data provided via a null-terminated memory pointer.
/// </summary>
/// <remarks>
/// This can act as a pointer alternative since it only takes one pointer field.
/// </remarks>
public readonly struct InputPtrParser(nint InputPtr)
{
    private unsafe readonly byte* BytePtr => (byte*)InputPtr;
    /// <summary>
    /// Returns a <see cref="ReadOnlySpan{byte}"/> representing the byte sequence starting from the input pointer
    /// until the first null terminator ('\0').
    /// </summary>
    /// <returns>A <see cref="ReadOnlySpan{byte}"/> containing the data, or an empty span if the input pointer is null.</returns>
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

    /// <summary>
    /// Dereferences an unmanaged value of type T directly from the raw input memory pointer.
    /// </summary>
    /// <typeparam name="T">The unmanaged type to parse.</typeparam>
    /// <returns>The parsed unmanaged value T.</returns>
    public unsafe T Parse<T>() where T : unmanaged
    {
        var casted = (T*)InputPtr;
        return *casted;
    }
}
