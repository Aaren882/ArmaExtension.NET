using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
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

    public nint ContextArgsPtr { get; init; } = 0;
    public int ContextArgsCount { get; init; } = 0;

    public nint CallbackPtr { get; init; } = 0;

    /// <summary>
    /// The timestamp when this method instance was created.
    /// </summary>
    /// <value>The starting timestamp of the method execution.</value>
    public long StartTimestamp { get; } = Stopwatch.GetTimestamp();

    public bool HasOutput => OutputPtr != 0 && OutputSize != 0;
    public bool HasFunctionInput => FunctionInput != 0;
    public bool HasArgsInput => Argv != 0 && Argc > 0;
    public bool HasCallbackPtr => CallbackPtr != 0;
    public bool HasCallContext => ContextArgsPtr != 0 && ContextArgsCount > 0;

    public unsafe readonly InputPtrParser GetInputParser()
    {
        if (!HasFunctionInput)
            throw new NullReferenceException(nameof(FunctionInput));

        return new(FunctionInput);
    }
    /// <summary>
    /// Gets an OutputBuilder for this method instance.
    /// </summary>
    /// <exception cref="InvalidOperationException">if the method instance does not have an output defined (OutputPtr or OutputSize is 0)</exception>
    /// <returns>A readonly OutputBuilder used to construct the output data.</returns>
    public unsafe readonly OutputBuilder GetOutputBuilder()
    {
        if (!HasOutput)
            throw new InvalidOperationException("Output pointer or size is null.");

        return new(OutputPtr, OutputSize);
    }

    public unsafe readonly CallContextParser GetCallContextParser()
    {
        if (!HasCallContext)
            throw new InvalidOperationException("CallContext pointer or size is null.");

        return new(ContextArgsPtr, ContextArgsCount);
    }

    /// <summary>
    /// Returns the Input function name as a string.
    /// </summary>
    /// <remarks>
    /// This method creates a copied <see cref="string"/> in the memory.
    /// </remarks>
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

    /// <summary>
    /// Converts the raw argument pointers into an array of string copies.
    /// </summary>
    /// <remarks>
    /// This method creates a copied <see cref="string[]"/> in the memory.
    /// </remarks>
    /// <returns><see cref="string[]"/> where each string represents a <see cref="RVExtensionArgs"/> argument.</returns>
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
    /// <summary>
    /// Returns a read-only span of pointers to the arguments.
    /// </summary>
    /// <returns><p><see cref="nint"/> of <see cref="ReadOnlySpan"/> containing the pointers to the function arguments. Returns an empty span if no arguments are present.</p></returns>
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
    /// <remarks>
    /// This method creates a copied <see cref="string"/> to parse the <see cref="Index"/> value.
    /// </remarks>
    /// <returns><see cref="True"/> if the argument was successfully parsed; otherwise, <see cref="false"/>.</returns>
    public bool TryParseArg<T>(int index, out T? result) where T : IUtf8SpanParsable<T>
    {
        var argSpan = GetArgsPointerSpan();
        if (argSpan.Length <= index)
            throw new IndexOutOfRangeException($"Index {index} is out of range.");

        InputPtrParser parser = new(argSpan[index]);
        return T.TryParse(
            parser.AsSpan(),
            null,
            out result
        );
    }

    public void LogInformation(string message)
        => RVRuntime.LogInfo(RVRuntime.RuntimeLogger, RVType, message);

    //- Results -//
    [UnscopedRef]
    public RVResult Ok(string? output = null, int code = 0) =>
        new(this, isSuccess: true, code: code, message: output);

    [UnscopedRef]
    public RVResult Fail(string error, int code = -1, Exception? ex = null) =>
        new(this, isSuccess: false, code: code, message: error, exception: ex);
}
