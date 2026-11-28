using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace ArmaExtension.NET.RV;

public partial class RVRuntime
{
    internal static ILogger RuntimeLogger = NullLogger<RVRuntime>.Instance;

    [LoggerMessage(
        EventId = 1,
        Level = LogLevel.Debug,
        Message = "[{EntryPoint}] Succeeded in {ElapsedMs:F3} ms (Code: {Code})")]
    internal static partial void LogSuccess(ILogger logger, RVExport entryPoint, double elapsedMs, int code);

    [LoggerMessage(
        EventId = 2,
        Level = LogLevel.Warning,
        Message = "[{EntryPoint}] Failed in {ElapsedMs:F3} ms (Code: {Code}): {Message}")]
    internal static partial void LogFailure(ILogger logger, RVExport entryPoint, double elapsedMs, int code, string? message);

    [LoggerMessage(
        EventId = 3,
        Level = LogLevel.Error,
        Message = "[{EntryPoint}] Unhandled exception in {ElapsedMs:F3} ms (Code: {Code}): {Message}")]
    internal static partial void LogException(ILogger logger, Exception exception, RVExport entryPoint, double elapsedMs, int code, string? message);

    [LoggerMessage(
        EventId = 4,
        Level = LogLevel.Information,
        Message = "[{EntryPoint}] {Message}")]
    internal static partial void LogInfo(ILogger logger, RVExport entryPoint, string message);
}
