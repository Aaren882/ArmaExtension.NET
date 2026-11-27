using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using ArmaExtensionTool.RV;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Example.Service;

public class FunctionRegistry
{
    private readonly ILogger<FunctionRegistry> Logger;
    private readonly IServiceProvider ServiceProvider;

    public delegate RVResult RegistryAction(IServiceProvider sp, in RVMethod method);
    private delegate RVResult InnerRegistryAction<in T>(T instance, in RVMethod method);

    public readonly Dictionary<string, RegistryAction> Methods;

    public FunctionRegistry(
      ILogger<FunctionRegistry> logger,
      IServiceProvider serviceProvider
    )
    {
        Logger = logger;
        ServiceProvider = serviceProvider;
        Methods = MapActions<RVFeatureFlagService>();
    }

    public RVResult Execute(in RVMethod method)
    {
        var input = method.GetFunctionString();

        //- Trying find the action
        if (!Methods.TryGetValue(input, out var action))
            return method.Fail("NO METHOD IS FOUND.");

        return action(ServiceProvider, in method);
    }

    public Dictionary<string, RegistryAction> MapActions<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] T>() where T : class
    {
        //- Create dictionary
        Dictionary<string, RegistryAction> MethodsDict = new(StringComparer.OrdinalIgnoreCase);

        //- Look through all instance's public methods
        var actionType = typeof(T);
        var instanceMethods = actionType.GetMethods(
          BindingFlags.Public |
          BindingFlags.Instance |
          BindingFlags.DeclaredOnly
        );

        //- Filtering signatures
        var methods = instanceMethods
            .Where(m =>
            {
                var p = m.GetParameters();
                var paramCheck = p[0].ParameterType == typeof(RVMethod).MakeByRefType();
                var returnCheck = m.ReturnType == typeof(RVResult);

                return p.Length == 1 && paramCheck && returnCheck;
            }).ToArray();

        Logger.LogInformation("({FuncName}) => {ActionTypeName} registered {Count} key(s).", nameof(MapActions), actionType.FullName, methods.Length);

        //- Update dictionary
        foreach (var method in methods)
        {
            Logger.LogDebug("{ActionsMapName} : {MethodName}", nameof(MapActions), method.Name);

            var innerDelegate = method.CreateDelegate<InnerRegistryAction<T>>();

            MethodsDict[method.Name] = (IServiceProvider sp, in RVMethod rvMethod) =>
            {
                //- Get DI <T> service (e.g "RVFeatureFlagService" in this case)
                var instance = sp.GetRequiredService<T>();
                return innerDelegate(instance, in rvMethod);
            };
        }

        return MethodsDict;
    }
}
