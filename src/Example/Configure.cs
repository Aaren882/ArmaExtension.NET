using System.Threading.Channels;
using ArmaExtension.NET.RV;
using ArmaExtension.NET.Service;
using Example.Background;
using Example.Service;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ZLogger;

namespace Example;

public static class LoggerBase
{
    private const string AppName = "ExampleApp";
    private static readonly string LogFileName = Path.Combine(
        AppContext.BaseDirectory,
        AppName,
        "Logs",
        $"{DateTime.Now:yyyy-MM-dd.HH-mm-ss}.log"
    );

    public static RVRuntimeBuilder RVStarterConfigure(this RVRuntimeBuilder builder)
    {
        builder
           //- (OPTIONAL) Setup Runtime Logger (good for profiling and debugging)
           .UseLogger(builder =>
           {
               builder
                   .ClearProviders()
                   .SetMinimumLevel(LogLevel.Debug)
                   .UseDefaultFileLogger();
           })
           //- (OPTIONAL) Setup Initial RVFeatureFlags
           .SetFeatureFlags(
            //    RVFeatureFlags.ContextArgumentsVoidPtr |
            //    RVFeatureFlags.ContextStackTrace |
               RVFeatureFlags.ContextNoDefaultCall |
               RVFeatureFlags.ArgumentNoEscapeString
           );

        return builder;
    }
    public static RVRuntimeBuilder InjectServices(this RVRuntimeBuilder builder)
    {
        builder.Services
            .AddSingleton<RVFeatureFlagService>()
            .AddSingleton<FunctionRegistry>() //- Custom function registry
            .AddSingleton<IRVCallbackRegistry, RVCallbackRegistry>(); //- CallbackRegistry for "RVExtensionCallback"

        //- BackgroundService Example
        builder.Services
            .AddSingleton<SampleBackgroundService>() //- Sample Example
            .AddSingleton<HostedServiceHandler>(); //- BackgroundServices Starter

        //- Add Hosted Background Service (e.g. Async worker)
        builder.Services
            .AddHostedService<SampleBackgroundService>(sp =>
                sp.GetRequiredService<SampleBackgroundService>()
            );

        //- Add DI Loggers
        builder.Services.AddLogging(builder =>
        {
            builder.ClearProviders();
            builder.UseDefaultFileLogger();
        });
        return builder;
    }
    public static ILoggingBuilder UseDefaultFileLogger(this ILoggingBuilder Builder)
    {
        Builder
            .AddZLoggerFile(
                LogFileName,
                options =>
                {
                    options.FileShared = true;
                    options.UsePlainTextFormatter(formatter =>
                    {
                        formatter.SetPrefixFormatter($"{0} ({2}) [{1:short}] ", (in MessageTemplate template, in LogInfo info) => template.Format($"{info.Timestamp.Local.DateTime:HH-mm-ss}", info.LogLevel, info.Category));
                        formatter.SetExceptionFormatter((writer, ex) => Utf8StringInterpolation.Utf8String.Format(writer, $"{ex}"));
                    });
                }
            );

        return Builder;
    }
}
