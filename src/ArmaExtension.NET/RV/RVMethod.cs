
using System.Diagnostics;
using System.Text;
using ArmaExtension.NET.Helpers;

namespace ArmaExtension.NET.RV;

public readonly record struct RVMethod(RVExport RVType)
{
    public nint OutputPtr { get; init; } = 0;
    public int OutputSize { get; init; } = 0;

    public nint FunctionInput { get; init; } = 0;

    public nint Argv { get; init; } = 0;
    public int Argc { get; init; } = 0;

    public nint CallbackPtr { get; init; } = 0;

    public long StartTimestamp { get; } = Stopwatch.GetTimestamp();

    public bool HasOutput => OutputPtr != 0 && OutputSize != 0;
    public bool HasFunctionInput => FunctionInput != 0;
    public bool HasArgsInput => Argv != 0 && Argc > 0;
    public bool HasCallbackPtr => CallbackPtr != 0;

    internal unsafe readonly InputPtrParser GetInputParser()
    {
        if (!HasFunctionInput)
            throw new NullReferenceException(nameof(FunctionInput));

        return new(FunctionInput);
    }
    internal unsafe readonly OutputBuilder GetOutputBuilder()
    {
        if (!HasOutput)
            throw new InvalidOperationException("Output pointer or size is null.");

        return new(OutputPtr, OutputSize);
    }

    /// <summary>
    /// Returns the Input function name as a copied string.
    /// </summary>
    /// <returns>The Input function name.</returns>
    public string GetFunctionString()
    {
        var parser = GetInputParser();
        return Encoding.UTF8.GetString(parser.AsSpan());
    }
    /// <summary>
    /// Returns the function name as a read-only span bytes.
    /// </summary>
    /// <returns><see cref="ReadOnlySpan" /> representing the function name in <see cref="byte"/> instead a copied string.</returns>
    public readonly ReadOnlySpan<byte> GetFunctionBuffer()
    {
        var parser = GetInputParser();
        return parser.AsSpan();
    }

    public unsafe string[] GetArgStringArray()
    {
        var argSpan = GetArgsPointerSpan();
        var result = new string[argSpan.Length];

        for (int i = 0; i < result.Length; i++)
        {
            var v = argSpan[i];
            InputPtrParser parser = new(v);
            result[i] = Encoding.UTF8.GetString(parser.AsSpan());
        }

        return result;
    }
    public unsafe readonly ReadOnlySpan<nint> GetArgsPointerSpan()
    {
        if (!HasArgsInput)
            return [];

        return new((byte**)Argv, Argc);
    }

    /// <summary>
    /// Attempts to parse an argument at the specified index into the type T.
    /// </summary>
    /// <typeparam name="T">The target type of the argument, which must implement <see cref="IParsable{T}"/>.</typeparam>
    /// <param name="index">The zero-based index of the argument to parse.</param>
    /// <param name="result">The parsed value, if successful.</param>
    /// <exception cref="IndexOutOfRangeException">Throw on query index is out of range.</exception>
    /// <returns><see cref="True"/> if the argument was successfully parsed; otherwise, <see cref="false"/>.</returns>
    public bool TryParseArg<T>(int index, out T? result) where T : IParsable<T>
    {
        var argSpan = GetArgsPointerSpan();
        if (argSpan.Length <= index)
            throw new IndexOutOfRangeException($"Index {index} is out of range.");

        InputPtrParser parser = new(argSpan[index]);
        return T.TryParse(
            Encoding.UTF8.GetString(parser.AsSpan()),
            null,
            out result
        );
    }

    public void LogInformation(string message)
        => RVRuntime.LogInfo(RVRuntime.RuntimeLogger, RVType, message);

    //- Results -//
    public RVResult Ok(string? output = null, int code = 0) =>
        new(this, isSuccess: true, code: code, message: output);

    public RVResult Fail(string error, int code = -1, Exception? ex = null) =>
        new(this, isSuccess: false, code: code, message: error, exception: ex);
}
