using ArmaExtension.NET.RV;
using Microsoft.Extensions.Logging;

namespace ArmaExtension.NET;

/// <summary>
/// Defines the contract for an extension implementation that provides essential configuration
/// and version information required to initialize the <see cref="RVRuntime"/>.
/// </summary>
public interface IRVRuntimeStarter
{
    /// <summary>
    /// <para>
    /// Gets the version string of the runtime provided by your extension.
    /// </para>
    /// This string is used during the runtime initialization process.
    /// </summary>
    /// <remarks>
    /// <example>
    /// <code>
    /// //- Quick Example
    /// public class MyNewExtensionStarter : IRVRuntimeStarter
    /// {
    ///     public string Version => "1.0.0";
    ///     ...
    /// }
    /// </code>
    /// </example>
    /// </remarks>
    /// <returns>The version string of the <see cref="RVRuntime"/>.</returns>
    string Version { get; }

    /// <summary>
    /// Applies all necessary configuration settings, such as services and dependencies,
    /// to the provided <see cref="RVRuntimeBuilder"/>.
    /// </summary>
    /// <param name="builder">The builder instance to configure.</param>
    void Configure(RVRuntimeBuilder builder);
}

/// <summary>
/// <para>
/// A generic static factory for initializing and accessing the <see cref="RVRuntime"/> instance.
/// </para>
/// It uses an implementation of <see cref="IRVRuntimeStarter"/> to configure the runtime.
/// </summary>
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
