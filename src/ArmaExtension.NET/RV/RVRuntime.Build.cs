using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace ArmaExtension.NET.RV;

public partial class RVRuntime
{
    internal readonly string Version;
    internal readonly IServiceProvider ServiceProvider;

    internal RVRuntime(RVRuntimeBuilder builder, ServiceProvider serviceProvider)
    {
        Version = builder.Version;
        RuntimeLogger = builder.Logger ?? NullLogger<RVRuntime>.Instance;
        ServiceProvider = serviceProvider;
    }
}
