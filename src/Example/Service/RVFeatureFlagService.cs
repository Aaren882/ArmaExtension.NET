using ArmaExtension.NET.RV;
using ArmaExtension.NET.Service;
using Microsoft.Extensions.Logging;

namespace Example.Service;

public class RVFeatureFlagService(
    ILogger<RVFeatureFlagService> logger,
    IRVCallbackRegistry callbackRegistry,
    RVCallContextRegistry callContextRegistry
)
{
    public RVResult SetFlags(in RVMethod method)
    {
        var flagStrings = method.GetArgStringArray();
        var flags = flagStrings.Aggregate(
          RVFeatureFlags.None,
          (acc, next) =>
          {
              //- Trim \" that given by ArmA
              var trimmed = next.Trim('\"');

              if (Enum.TryParse<RVFeatureFlags>(trimmed, out var flag))
                return acc | flag;

              return acc | RVFeatureFlags.None;
          });

        //- Log CallContext Infos -//
        RVRuntime.RVExtensionRequestContext(); //- Request Context
        logger.LogInformation("CallContext: {Context}", callContextRegistry.RVCallContext);

        logger.LogInformation("Current FeatureFlag: {curFlag}", RVRuntime.RVExtensionFeatureFlags);
        RVRuntime.SetRVExtensionFeatureFlags(flags);
        logger.LogInformation("Set FeatureFlags: {flags}", flags);

        //- Use RVExtensionCallBack
        callbackRegistry.Callback("MyCallBack", "MyCallbackFunction", $"[{flags}]");

        return method.Ok($"{flags}");
    }
}
