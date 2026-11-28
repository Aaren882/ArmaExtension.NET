using ArmaExtension.NET;
using ArmaExtension.NET.RV;
using ArmaExtension.NET.Service;
using Example;
using Example.Service;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace MarshalTest;

public class Program : IRVRuntimeStarter
{
    public string Version => "Test";

    public void Configure(RVRuntimeBuilder builder)
    {
        //- The DI Loggers
        builder.Services.AddLogging(builder =>
        {
            builder
                .SetMinimumLevel(LogLevel.Debug)
                .AddConsole();
        });

        //- Set RVRuntime Logger
        builder
            .InjectServices()
            .UseLogger(builder =>
            {
                builder
                    .SetMinimumLevel(LogLevel.Debug)
                    .AddConsole();
            });
    }

    //- My ConsoleApp Testbed
    public static unsafe void Main(string[] args)
    {
        var sp = RVRuntime<Program>.ServiceProvider;
        var registry = sp.GetRequiredService<FunctionRegistry>();
        var callbackReg = sp.GetRequiredService<IRVCallbackRegistry>();
        _ = Console.ReadLine();
    }
}
