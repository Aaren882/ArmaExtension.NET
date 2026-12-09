using ArmaExtension.NET;
using ArmaExtension.NET.Interop;
using ArmaExtension.NET.RV;
using ArmaExtension.NET.Service;
using Example.Service;
using Microsoft.Extensions.DependencyInjection;

namespace Example;

//- Exports DLL Entry -//
public class DllEntry : IRVRuntimeStarter
{
    //- #NOTE - Don't get Version from assembly, Antivirus may start bitching you.
    // private readonly string _version = typeof(DllEntry).Assembly
    //     .GetCustomAttribute<AssemblyInformationalVersionAttribute>()!
    //     .InformationalVersion;

    public string Version => "v1.0.1";
    public void Configure(RVRuntimeBuilder builder)
    {
        builder.Services
            .AddSingleton<RVFeatureFlagService>()
            .AddSingleton<FunctionRegistry>() //- Custom function registry
            .AddSingleton<RVCallContextRegistry>() //- CallContextRegistry for "RVExtensionContext"
            .AddSingleton<IRVCallbackRegistry, RVCallbackRegistry>(); //- CallbackRegistry for "RVExtensionCallback"

        // Setup DI
        builder
            .RVStarterConfigure()
            .InjectServices();
    }

    /// <summary>
    /// Executes the logic defined by an RVMethod, wrapping the call in <see cref="RVResult"/> for robust error handling and integration with Dependency Injection (DI). It also includes default try/catch for safety.
    /// </summary>
    /// <param name="method">The <see cref="RVMethod"/> instance whose logic is to be executed.</param>
    /// <returns><see cref="RVResult"/> indicating the success or failure of the executed logic.</returns>
    [ArmaExport(RVExport.RVExtensionVersion)]
    public static RVResult RVExtensionVersion(in RVMethod method)
    {
        if (!method.HasOutput)
            return method.Fail("Output buffer is null");

        //: RVExtensionVersion only be ran once, so you can initialize your services here
        var hostedService = RVRuntime<DllEntry>
            .ServiceProvider
            .GetRequiredService<HostedServiceHandler>();

        hostedService.Start(); //- Start Background Services

        //- Print your Version
        var version = RVRuntime<DllEntry>.Version;
        return method.Ok(version);

        //- or just print <Version> from .csproj
        // return method.Ok();
    }

    [ArmaExport(RVExport.RVExtensionRegisterCallback)]
    public static RVResult RVExtensionRegisterCallback(in RVMethod method)
    {
        if (!method.HasCallbackPtr)
            return method.Fail("Callback pointer is null");

        var callbackRegistry = RVRuntime<DllEntry>
            .ServiceProvider
            .GetRequiredService<IRVCallbackRegistry>();

        return callbackRegistry.SetCallBack(in method);
    }
    [ArmaExport(RVExport.RVExtensionContext)]
    public static RVResult RVExtensionContext(in RVMethod method)
    {
        if (!method.HasCallContext)
            return method.Fail("CallContext pointer is null");

        var callContextRegistry = RVRuntime<DllEntry>
            .ServiceProvider
            .GetRequiredService<RVCallContextRegistry>();

        return callContextRegistry.SetContext(in method);
    }

    /// <summary>
    /// Echoes the input string provided by the RVMethod and returns it.
    /// </summary>
    /// <param name="method">The <see cref="RVMethod"/> instance containing the input data.</param>
    /// <returns><see cref="RVResult"/> containing the echoed input string upon success.</returns>
    [ArmaExport(RVExport.RVExtension)]
    public static RVResult RVExtension(in RVMethod method)
    {
        if (!method.HasOutput)
            return method.Fail("Output buffer is null");

        //- Echoing the input -//
        var fncString = method.GetFunctionString();
        return method.Ok(fncString);
    }

    /// <summary>
    /// Updates the RV feature flags based on the input string provided via the method context.
    /// </summary>
    /// <param name="method">The method instance containing context and input data.</param>
    /// <returns>An RVResult indicating the success or failure of the flag update.</returns>
    [ArmaExport(RVExport.RVExtensionArgs)]
    internal static RVResult RVExtensionArgs(in RVMethod method)
    {
        if (!method.HasOutput)
            return method.Fail("Output buffer is null");

        var sp = RVRuntime<DllEntry>.ServiceProvider;
        var registry = sp.GetRequiredService<FunctionRegistry>();

        //- Execute with registry router
        var result = registry.Execute(in method);
        return result;
    }

    //- Direct Passthrough (if you prefer more manual works)
    /* [ArmaExport(RVExport.RVExtensionArgs)]
    internal static int RVExtensionArgs(nint outputPrt, int outputSize, nint functionPtr, nint argsPrt, int argCount)
    {
        return -1;
    } */
}
