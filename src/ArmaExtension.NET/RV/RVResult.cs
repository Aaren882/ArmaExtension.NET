using System.Diagnostics;
using Microsoft.Extensions.Logging;

namespace ArmaExtension.NET.RV;

/// <summary>
/// <para>
/// <b>A stack-only reference type (<c>ref struct</c>).</b> Represents the result of a call to an <see cref="RVMethod"/>.
/// </para>
/// </summary>
/// <remarks>
/// <para>
/// <see cref="RVResult"/> holds a <c>ref readonly</c> pointer back to the original <see cref="RVMethod"/>
/// and cannot outlive its stack scope or be returned from a method where <see cref="RVMethod"/> is a local variable.
/// </para>
/// <para>
/// <example>
/// ✅ Correct Usage:
/// <code>
/// // 1. Consumed within the same stack scope as the RVMethod instance
/// var method = new RVMethod() { OutputSize = 100 };
/// var result = method.Ok();
/// Console.WriteLine(result.Context);
///
/// // 2. Returned from a method when RVMethod is passed in by the caller
/// RVResult Execute(in RVMethod context)
/// {
///     return context.Ok();
/// }
/// </code>
/// 🔶 Incorrect Example (will not compile):
/// <code>
/// // ❌ COMPILE ERROR:
/// // The hidden local `RVMethod` dies when MakeResult() exits, so `RVResult` cannot escape via `return`.
/// RVResult MakeResult()
/// {
///     return new RVMethod() { OutputSize = 100 }.Ok();
/// }
/// </code>
/// </example>
/// </para>
/// </remarks>
public readonly ref struct RVResult
{
    private readonly ref readonly RVMethod Context;
    public bool IsSuccess { get; }
    public int Code { get; }
    public string? Message { get; }
    public Exception? Exception { get; }

    internal RVResult(in RVMethod context, bool isSuccess, int code, string? message, Exception? exception = null)
    {
        Context = ref context;
        IsSuccess = isSuccess;
        Code = code;
        Message = message;
        Exception = exception;
    }

    public int Flush()
    {
        if (!IsSuccess)
        {
            var elapsedMs = Stopwatch.GetElapsedTime(Context.StartTimestamp).TotalMilliseconds;
            if (Exception is not null)
                RVRuntime.LogException(RVRuntime.RuntimeLogger, Exception, Context.RVType, elapsedMs, Code, Message);
            else
                RVRuntime.LogFailure(RVRuntime.RuntimeLogger, Context.RVType, elapsedMs, Code, Message);
        }
        else if (RVRuntime.RuntimeLogger.IsEnabled(LogLevel.Debug))
        {
            var elapsedMs = Stopwatch.GetElapsedTime(Context.StartTimestamp).TotalMilliseconds;
            RVRuntime.LogSuccess(RVRuntime.RuntimeLogger, Context.RVType, elapsedMs, Code);
        }

        if (Message is not null && Context.HasOutput)
        {
            Context.GetOutputBuilder().TryWrite(Message);
        }

        return Code;
    }
}
