using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using ArmaExtension.NET.Helpers;

namespace ArmaExtension.NET.RV;

/// <summary>
/// <para>
/// Represents a method exported from the Arma engine's native layer (RV).
/// </para>
/// This struct encapsulates all necessary metadata and pointers required to execute and inspect a specific native method.
/// </summary>
public readonly record struct RVMethod(RVExport RVType)
{
    /// <summary>
    /// <para>
    /// Gets the native pointer to the method's output data buffer.
    /// </para>
    /// e.g. <see cref="RVExtensionVersion"/>/<see cref="RVExtension"/>/<see cref="RVExtensionArgs"/>...
    /// </summary>
    /// <value>A native pointer (<see cref="nint"/>) to the memory location where the method writes its output.</value>
    public nint OutputPtr { get; init; } = 0;
    /// <summary>
    /// <para>
    /// Gets the size (in bytes) of the method's output data.
    /// </para>
    /// e.g. <see cref="RVExtensionVersion"/>/<see cref="RVExtension"/>/<see cref="RVExtensionArgs"/>...
    /// </summary>
    /// <value>The total size in bytes of the data written to <see cref="OutputPtr"/>.</value>
    public int OutputSize { get; init; } = 0;

    /// <summary>
    /// <para>
    /// Gets the native pointer to the method's output data buffer.
    /// </para>
    /// e.g. <see cref="RVExtension"/>/<see cref="RVExtensionArgs"/>...
    /// </summary>
    /// <value>A native pointer (<see cref="nint"/>) to the memory location where the method writes its output.</value>
    public nint FunctionInput { get; init; } = 0;

    /// <summary>
    /// <para>
    /// Gets the native pointer to the raw array of argument pointers passed to the method.
    /// </para>
    /// e.g. <see cref="RVExtensionArgs"/>
    /// </summary>
    /// <value>A native pointer (<see cref="nint"/>) to the array containing pointers to each argument.</value>
    public nint Argv { get; init; } = 0;
    /// <summary>
    /// <para>
    /// Gets the count of arguments passed to the method.
    /// </para>
    /// e.g. <see cref="RVExtensionArgs"/>
    /// </summary>
    /// <value>The total number of arguments (<see cref="Argc"/>) expected by the method.</value>
    public int Argc { get; init; } = 0;

    /// <summary>
    /// <para>
    /// Gets the native pointer to the context arguments.
    /// </para>
    /// e.g. <see cref="RVExtensionContext"/>
    /// </summary>
    /// <value>The native pointer to the context arguments.</value>
    public nint ContextArgsPtr { get; init; } = 0;
    /// <summary>
    /// <para>
    /// Gets the count of context arguments.
    /// </para>
    /// e.g. <see cref="RVExtensionContext"/>
    /// </summary>
    /// <value>The total number of context arguments expected by the method.</value>
    /// <value>The number of context arguments.</value>
    public int ContextArgsCount { get; init; } = 0;

    /// <summary>
    /// <para>
    /// Gets the native pointer to the callback function handler.
    /// </para>
    /// e.g. <see cref="RVExtensionRegisterCallback"/>
    /// </summary>
    /// <value>The native pointer to the callback function.</value>
    public nint CallbackPtr { get; init; } = 0;

    /// <summary>
    /// The timestamp when this method instance was created.
    /// </summary>
    /// <remarks>
    /// This value records the starting timestamp of the method execution for performance measurement.
    /// </remarks>
    /// <value>The starting timestamp of the method execution.</value>
    public long StartTimestamp { get; } = Stopwatch.GetTimestamp();

    /// <summary>
    /// Gets a value indicating whether this method has an output defined.
    /// </summary>
    /// <value>
    /// <para>
    /// True if both <see cref="OutputPtr"/> and <see cref="OutputSize"/> are non-zero.
    /// </para>
    /// otherwise, false.
    /// </value>
    public bool HasOutput => OutputPtr != 0 && OutputSize != 0;
    /// <summary>
    /// Gets a value indicating whether the method expects a function input.
    /// </summary>
    /// <value>
    /// <para>
    /// True if <see cref="FunctionInput"/> is non-zero.
    /// </para>
    /// otherwise, false.
    /// </value>
    public bool HasFunctionInput => FunctionInput != 0;
    /// <summary>
    /// Gets a value indicating whether the method accepts arguments.
    /// </summary>
    /// <value>
    /// <para>
    /// True if <see cref="Argv"/> is non-zero and <see cref="Argc"/> is greater than zero.
    /// </para>
    /// otherwise, false.
    /// </value>
    public bool HasArgsInput => Argv != 0 && Argc > 0;
    /// <summary>
    /// Gets a value indicating whether a callback pointer is set.
    /// </summary>
    /// <value>
    /// <para>
    /// True if <see cref="CallbackPtr"/> is non-zero.
    /// </para>
    /// otherwise, false.
    /// </value>
    public bool HasCallbackPtr => CallbackPtr != 0;
    /// <summary>
    /// Gets a value indicating whether context arguments are present.
    /// </summary>
    /// <value>
    /// <para>
    /// True if <see cref="ContextArgsPtr"/> is non-zero and <see cref="ContextArgsCount"/> is greater than zero.
    /// </para>
    /// otherwise, false.
    /// </value>
    public bool HasCallContext => ContextArgsPtr != 0 && ContextArgsCount > 0;

    /// <summary>
    /// Gets a parser object for the method's function input.
    /// </summary>
    /// <returns>An <see cref="InputPtrParser"/> instance initialized with the function input pointer.</returns>
    /// <exception cref="NullReferenceException">Thrown if the method does not have a function input defined (<see cref="HasFunctionInput"/> is false).</exception>
    public unsafe readonly InputPtrParser GetInputParser()
    {
        if (!HasFunctionInput)
            throw new NullReferenceException(nameof(FunctionInput));

        return new(FunctionInput);
    }
    /// <summary>
    /// Gets an <see cref="OutputBuilder"/> for this method instance, enabling the construction and retrieval of the output data.
    /// </summary>
    /// <returns>A readonly <see cref="OutputBuilder"/> used to construct the output data.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the method instance does not have an output defined (<see cref="HasOutput"/> is false).</exception>
    public unsafe readonly OutputBuilder GetOutputBuilder()
    {
        if (!HasOutput)
            throw new InvalidOperationException("Output pointer or size is null.");

        return new(OutputPtr, OutputSize);
    }

    /// <summary>
    /// Gets a parser object for the call context arguments, enabling safe access to context data.
    /// </summary>
    /// <returns><see cref="CallContextParser"/> instance initialized with the call context pointers and count. This instance is read-only.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the method does not have call context defined (<see cref="HasCallContext"/> is false).</exception>
    public unsafe readonly CallContextParser GetCallContextParser()
    {
        if (!HasCallContext)
            throw new InvalidOperationException("CallContext pointer or size is null.");

        return new(ContextArgsPtr, ContextArgsCount);
    }

    /// <summary>
    /// Returns the Input function name as a managed string copy.
    /// </summary>
    /// <remarks>
    /// This method safely allocates memory and creates a copied <see cref="string"/> based on the function input buffer, ensuring data integrity outside of native memory.
    /// </remarks>
    /// <returns>The Input function name as a managed string.</returns>
    public string GetFunctionString()
    {
        var parser = GetInputParser();
        return Encoding.UTF8.GetString(parser.AsSpan());
    }
    /// <summary>
    /// Returns a read-only span of bytes representing the function name directly from memory.
    /// </summary>
    /// <returns><see cref="ReadOnlySpan{byte}" /> representing the function name, avoiding managed string copying for high-performance inspection.</returns>
    public readonly ReadOnlySpan<byte> GetFunctionBuffer()
    {
        var parser = GetInputParser();
        return parser.AsSpan();
    }

    /// <summary>
    /// Converts raw argument pointers into a managed array of string copies.
    /// </summary>
    /// <remarks>
    /// This method iterates over the arguments, parses each pointer, and creates a new managed string copy for each argument.
    /// </remarks>
    /// <returns><see cref="string[]"/> where each element represents the string value of an argument.</returns>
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
    /// Returns a read-only span of pointers to the function arguments.
    /// </summary>
    /// <returns><p><see cref="nint"/> of <see cref="ReadOnlySpan{nint}"/> containing the pointers to the function arguments. Returns an empty span if no arguments are present.</p></returns>
    public unsafe readonly ReadOnlySpan<nint> GetArgsPointerSpan()
    {
        if (!HasArgsInput)
            return [];

        return new((byte**)Argv, Argc);
    }

    /// <summary>
    /// Attempts to parse an argument at the specified index into the type T.
    /// </summary>
    /// <typeparam name="T">The target type of the argument. Must implement <see cref="IUtf8SpanParsable{T}"/>.</typeparam>
    /// <param name="index">The zero-based index of the argument to parse.</param>
    /// <param name="result">The parsed value, if successful.</param>
    /// <returns><c>true</c> if the argument was successfully parsed; otherwise, <c>false</c>.</returns>
    /// <exception cref="IndexOutOfRangeException">Thrown if the query index is out of range.</exception>
    /// <remarks>
    /// Internal string copying occurs to safely process and parse the argument value in managed memory.
    /// </remarks>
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

    /// <summary>
    /// Logs an information message using the runtime's integrated logging system.
    /// </summary>
    /// <param name="message">The informational message string to be logged by the runtime.</param>
    public void LogInformation(string message)
        => RVRuntime.LogInfo(RVRuntime.RuntimeLogger, RVType, message);

    //- Results -//
    /// <summary>
    /// Returns a successful result for the method execution.
    /// </summary>
    /// <param name="output">Optional output string returned by the method. If null, the output will be empty.</param>
    /// <param name="code">The execution code. Defaults to 0 (success).</param>
    /// <returns><see cref="RVResult"/> indicating successful completion of the method call.</returns>
    [UnscopedRef]
    public RVResult Ok(string? output = null, int code = 0) =>
        new(this, isSuccess: true, code: code, message: output);

    /// <summary>
    /// Returns a failure result for the method execution.
    /// </summary>
    /// <param name="error">The descriptive error message detailing why the method call failed.</param>
    /// <param name="code">The specific execution error code. Defaults to -1.</param>
    /// <param name="ex">Optional exception object associated with the failure, providing detailed context.</param>
    /// <returns><see cref="RVResult"/> indicating failure of the method call.</returns>
    [UnscopedRef]
    public RVResult Fail(string error, int code = -1, Exception? ex = null) =>
        new(this, isSuccess: false, code: code, message: error, exception: ex);
}
