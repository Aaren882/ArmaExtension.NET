using ArmaExtension.NET.RV;

namespace ArmaExtension.NET.Interop;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public sealed class ArmaExportAttribute(RVExport symbol) : Attribute
{
    public RVExport Symbol => symbol;
}
