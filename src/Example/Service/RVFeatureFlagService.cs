using ArmaExtension.NET.RV;
using ArmaExtension.NET.Service;
using Example.Background;
using Microsoft.Extensions.Logging;

namespace Example.Service;

public class RVFeatureFlagService(
    ILogger<RVFeatureFlagService> logger,
    IRVCallbackRegistry callbackRegistry,
    RVCallContextRegistry callContextRegistry,
    SampleBackgroundService backgroundService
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

        //- Try push request to the Background Service
        SampleBackgroundService.SimpleRequest request = new($"#Id_{Guid.NewGuid()}");
        if (!backgroundService.TryWrite(request))
        {
            logger.LogWarning("Fail to push the request. {Request}", request);
        }

        return method.Ok($"{flags}");
    }
}
