using ArmaExtension.NET.RV;

namespace ArmaExtension.NET.Service;

public class RVCallContextRegistry
{
    public RVExtensionCallContext? RVCallContext;

    public RVResult SetContext(in RVMethod method)
    {
        var callContextParser = method.GetCallContextParser();
        RVCallContext = callContextParser.ParseFullContext();

        return method.Ok();
    }
}
