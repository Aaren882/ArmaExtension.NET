using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace ArmaExtension.NET.RV;

/// <summary>
/// Represents the runtime instance for the RV system, managing its configuration and dependencies.
/// </summary>
public partial class RVRuntime
{
    /// <summary>
    /// The version string of the RV runtime.
    /// </summary>
    internal readonly string Version;
    /// <summary>
    /// The service provider instance used to resolve dependencies.
    /// </summary>
    internal readonly IServiceProvider ServiceProvider;

    /// <summary>
    /// Initializes a new instance of the RVRuntime.
    /// </summary>
    /// <param name="builder">The builder used to configure the runtime.</param>
    /// <param name="serviceProvider">The service provider used for dependency injection.</param>
    internal RVRuntime(RVRuntimeBuilder builder, ServiceProvider serviceProvider)
    {
        Version = builder.Version;
        RuntimeLogger = builder.Logger ?? NullLogger<RVRuntime>.Instance;
        ServiceProvider = serviceProvider;
    }
}
