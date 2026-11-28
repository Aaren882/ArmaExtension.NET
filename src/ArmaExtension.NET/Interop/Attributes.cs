using ArmaExtension.NET.RV;

namespace ArmaExtension.NET.Interop;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public sealed class ArmaExportAttribute(RVExport symbol) : Attribute
{
    public RVExport Symbol => symbol;
}

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public sealed class FrameworkInitAttribute(string version) : Attribute
{
    public string Version => version;
    public string? AppName { get; set; }
}
