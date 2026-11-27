using ArmaExtensionTool.RV;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace ArmaExtensionTool;

public interface IRVRuntimeStarter
{
    // Lazy<RVRuntime> Runtime { get; }
    /// <summary>
    /// Returns the version of the <see cref="RVRuntime"/> and logs the RV and Utility versions using the provided method.
    /// </summary>
    /// <returns>The version string of the RV runtime.</returns>
    string Version { get; }

    /// <summary>
    /// Configures the <see cref="RVRuntimeBuilder"/> with necessary runtime settings.
    /// </summary>
    /// <param name="builder">The <see cref="RVRuntimeBuilder"/></param>
    void Configure(RVRuntimeBuilder builder);
}

public static class RVRuntime<TStarter> where TStarter : IRVRuntimeStarter, new()
{
    private static readonly Lazy<RVRuntime> _runtime = new(static () =>
    {
        TStarter startup = new();
        RVRuntimeBuilder builder = new(startup.Version);

        startup.Configure(builder);
        var rv = builder.Build();

        builder.Logger.LogInformation("[{RVRuntime}] Initialized.", nameof(RVRuntime));

        return rv;
    });

    /// <summary>
    /// Returns the version been set on <see cref="IRVRuntimeStarter"/>.
    /// </summary>
    public static string Version => _runtime.Value.Version;

    /// <summary>
    /// Gets the service provider for the RV runtime.
    /// </summary>
    public static IServiceProvider ServiceProvider => _runtime.Value.ServiceProvider;
}
