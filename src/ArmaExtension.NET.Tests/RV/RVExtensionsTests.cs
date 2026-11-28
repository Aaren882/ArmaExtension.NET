using System.Text;
using Xunit;
using AwesomeAssertions;
using Microsoft.Extensions.Logging;
using static ArmaExtension.NET.RVRuntime;

namespace ArmaExtension.NET.RV.Tests;

public class RVExtensionsTests
{
    [FrameworkInit("1.0.0", AppName = nameof(RVExtensionsTests))]
    internal static void OnInit(FrameworkInitContext context)
    {
        // setup your ILogger
        var factory = LoggerFactory.Create(builder =>
        {
            builder
                .SetMinimumLevel(LogLevel.Debug)
                .AddConsole();
        });

        var logger = factory.CreateLogger(context.AppName);
        logger.LogInformation("Custom logger configured for v{Version}", context.Version);

        // Hand the logger back to the framework
        context.Logger = logger;
    }
    [Fact]
    public unsafe void RVExtensionVersionLogic_Should_ReturnSameVersionBytes()
    {
        const int size = 20;
        var buffer = new byte[size];
        fixed (byte* bufferPtr = buffer)
        {
            RVExtensions.RVExtensionVersionLogic(bufferPtr, size);
        }

        var expectBytes = Encoding.UTF8.GetBytes("1.0.0");

        // Assert
        buffer[..(expectBytes.Length)].Should().BeSameAs(expectBytes);
    }
}
