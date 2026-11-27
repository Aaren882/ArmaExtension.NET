
using System.Diagnostics;
using System.Text;
using ArmaExtensionTool.Helpers;

namespace ArmaExtensionTool.RV;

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
    /// Returns the function name as a read-only span of UTF8 bytes.
    /// </summary>
    /// <returns><see cref="ReadOnlySpan" /> representing the function name in UTF8 format instead UTF16 copied string.</returns>
    public readonly ReadOnlySpan<byte> GetFunctionUTF8()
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
    /* public unsafe readonly ReadOnlySpan<byte> GetArgUTF8(int index)
    {
        var argSpan = GetArgsPointerSpan();

        if ((uint)index >= (uint)argSpan.Length)
            throw new ArgumentOutOfRangeException(nameof(index));

        var v = (byte*)argSpan[index];
        InputPtrParser parser = new(v);
        return parser.AsSpan();
    } */

    public void LogInformation(string message)
        => RVRuntime.LogInfo(RVRuntime.RuntimeLogger, RVType, message);

    //- Results -//
    public RVResult Ok(string? output = null, int code = 0) =>
        new(this, isSuccess: true, code: code, message: output);

    public RVResult Fail(string error, int code = -1, Exception? ex = null) =>
        new(this, isSuccess: false, code: code, message: error, exception: ex);
}
