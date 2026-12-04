using System.Text;

namespace ArmaExtension.NET.Helpers;

/// <summary>
/// <para>
/// A struct used to write and manage an output buffer of bytes.
/// </para>
/// This wrapper is provided via an unmanaged pointer and size, allowing for efficient low-level writing operations.
/// </summary>
/// <remarks>
/// This struct is designed to be a lightweight, stack-allocated buffer wrapper for writing data like <see cref="string"/> or raw bytes.
/// </remarks>
public readonly ref struct OutputBuilder(nint OutputPtr, int OutputSize)
{
    /// <summary>
    /// Gets the unmanaged byte pointer to the output buffer.
    /// </summary>
    public unsafe readonly byte* BytePtr => (byte*)OutputPtr;
    /// <summary>
    /// Gets a read-only Span representation of the output buffer.
    /// </summary>
    public unsafe readonly Span<byte> Span => new(BytePtr, OutputSize);
    /// <summary>
    /// Gets the total size of the output buffer in bytes.
    /// </summary>
    public readonly int Size => OutputSize;

    /// <summary>
    /// Attempts to write a sequence of characters to the buffer using UTF8 encoding.
    /// </summary>
    /// <param name="input">The characters to write.</param>
    /// <returns>True if the input was successfully written (i.e., fits in the buffer); otherwise, false.</returns>
    public readonly bool TryWrite(ReadOnlySpan<char> input)
    {
        if (OutputSize < input.Length)
            return false;

        //- Clear Output Buffer
        Span.Clear();

        var written = Encoding.UTF8.GetBytes(input, Span);
        return written > 0;
    }
    /// <summary>
    /// Writes a sequence of raw bytes directly to the buffer.
    /// </summary>
    /// <param name="input">The bytes to write.</param>
    /// <exception cref="OverflowException">Thrown if the input length exceeds the buffer size.</exception>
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
