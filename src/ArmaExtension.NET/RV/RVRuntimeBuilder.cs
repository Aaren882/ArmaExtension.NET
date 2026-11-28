using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace ArmaExtension.NET.RV;

public sealed class RVRuntimeBuilder(string version)
{
    public ServiceCollection Services = new();
    internal readonly string Version = version;
    internal ILogger Logger = NullLogger<RVRuntime>.Instance;
    private RVFeatureFlags FeatureFlags { get; set; } = RVFeatureFlags.None;
    private ILoggerFactory? _ownedLoggerFactory;

    internal RVRuntime Build()
    {
        var sp = Services.BuildServiceProvider();

        //- Log version
        Logger.LogInformation("RV Version \"{Version}\".", Version);

        //- Log Utility library
        Logger.LogInformation("Utility Version \"{Version}\".", ExternalTool.VersionStr);

        //- Update initial FeatureFlags -//
        ExternalTool.SetRVExtensionFeatureFlags(FeatureFlags);
        Logger.LogInformation("Update \"RVExtensionFeatureFlags\": {Flags}", FeatureFlags);

        return new(this, sp);
    }

    public RVRuntimeBuilder UseLogger(Action<ILoggingBuilder> configure)
    {
        _ownedLoggerFactory?.Dispose();
        _ownedLoggerFactory = LoggerFactory.Create(configure);

        Logger = _ownedLoggerFactory.CreateLogger(nameof(RVRuntime));

		// Logger = LoggerFactory.Create(configure).CreateLogger("SYSTEM");
        return this;
    }
    public RVRuntimeBuilder SetFeatureFlags(RVFeatureFlags flags)
    {
        FeatureFlags = flags;
        return this;
    }
}
