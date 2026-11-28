using System.Diagnostics;
using Microsoft.Extensions.Logging;

namespace ArmaExtension.NET.RV;

public readonly record struct RVResult
{
    public RVMethod Context { get; }
    public bool IsSuccess { get; }
    public int Code { get; }
    public string? Message { get; }
    public Exception? Exception { get; }

    internal RVResult(RVMethod context, bool isSuccess, int code, string? message, Exception? exception = null)
    {
        Context = context;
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
