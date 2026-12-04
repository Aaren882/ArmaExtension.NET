using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace ArmaExtension.NET.RV;

/// <summary>
/// Builds and configures an instance of <see cref="RVRuntime"/> using the custom setup.
/// </summary>
public sealed class RVRuntimeBuilder(string version)
{
    /// <summary>
    /// The collection of services that will be used to build the service provider.
    /// </summary>
    public ServiceCollection Services = new();
    /// <summary>
    /// The version string of the RV runtime being built.
    /// </summary>
    internal readonly string Version = version;
    /// <summary>
    /// The logger instance used for logging runtime operations.
    /// </summary>
    internal ILogger Logger = NullLogger<RVRuntime>.Instance;
    /// <summary>
    /// The feature flags applied to the runtime.
    /// </summary>
    private RVFeatureFlags FeatureFlags { get; set; } = RVFeatureFlags.None;
    /// <summary>
    /// The logger factory owned by this builder, if configured.
    /// </summary>
    private ILoggerFactory? _ownedLoggerFactory;

    /// <summary>
    /// Builds and returns the configured RVRuntime instance.
    /// </summary>
    /// <returns>The fully constructed RVRuntime.</returns>
    internal RVRuntime Build()
    {
        var sp = Services.BuildServiceProvider();

        //- Log version
        Logger.LogInformation("RV Version \"{Version}\".", Version);

        //- Log Utility library
        Logger.LogInformation("Utility Version \"{Version}\".", RVRuntime.VersionStr);

        //- Update initial FeatureFlags -//
        RVRuntime.SetRVExtensionFeatureFlags(FeatureFlags);
        Logger.LogInformation("Update \"RVExtensionFeatureFlags\": {Flags}", FeatureFlags);

        return new(this, sp);
    }

    /// <summary>
    /// Configures the logging system for the runtime builder.
    /// </summary>
    /// <param name="configure">Action to configure the logging builder.</param>
    public RVRuntimeBuilder UseLogger(Action<ILoggingBuilder> configure)
    {
        _ownedLoggerFactory?.Dispose();
        _ownedLoggerFactory = LoggerFactory.Create(configure);

        Logger = _ownedLoggerFactory.CreateLogger(nameof(RVRuntime));

        return this;
    }
    /// <summary>
    /// Sets the feature flags for the runtime.
    /// </summary>
    /// <param name="flags">The feature flags to apply.</param>
    public RVRuntimeBuilder SetFeatureFlags(RVFeatureFlags flags)
    {
        FeatureFlags = flags;
        return this;
    }
}
