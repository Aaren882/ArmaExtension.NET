using ArmaExtension.NET.RV;
using ArmaExtension.NET.Service;

namespace Example.Service;

public class RVCallContextRegistry : IRVCallContextRegistry
{
    public RVExtensionCallContext? RVCallContext { get; set; }

    public RVResult SetContext(in RVMethod method)
    {
        var callContextParser = method.GetCallContextParser();
        RVCallContext = callContextParser.ParseFullContext();

        return method.Ok();
    }
}
