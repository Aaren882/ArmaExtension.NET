# 🛠️ Developing a New Extension

> [!TIP]
>  Check `"How to Export"` for more details and how it work in the background.

Creating a custom extension involves four main stages, defining the lifecycle from configuration to runtime export.

### 1. Defining the Runtime Starter (`IRVRuntimeStarter`)
The extension's entire runtime lifecycle begins by implementing `IRVRuntimeStarter` (in `RVRuntimeStarter.cs`). This interface is the contract that defines the runtime's version and, critically, provides the `Configure` method.

- **Goal:** Establish the foundation and configuration hooks for the entire extension.

**Implementation Focus:**
In your starter class, you must implement `Version` and `Configure`. The `Configure` method is where you wire up all your services.

```csharp
public class MyNewExtensionStarter : IRVRuntimeStarter
{
    public string Version => "1.0.0";

    public void Configure(RVRuntimeBuilder builder)
    {
        // This is where you register all custom logic and services.
        builder.Services.AddSingleton<IMyCustomService, MyCustomService>();
        
        //- Add DI Loggers
        builder.Services.AddLogging(builder => {
            builder.
                .ClearProviders()
                .SetMinimumLevel(LogLevel.Debug)
                .AddMyLoggerProvider(...);
        });

        builder
           //- (OPTIONAL) Setup Runtime background Logger (good for profiling and debugging)
           .UseLogger(builder =>
           {
               builder
                   .ClearProviders()
                   .SetMinimumLevel(LogLevel.Debug)
                   .AddMyLoggerProvider(b => { //- Personally prefer ZLogger
                      // ...
                   });
           })
           //- (OPTIONAL) Setup Initial RVFeatureFlags
           .SetFeatureFlags(
               RVFeatureFlags.ArgumentNoEscapeString
           );
    }
}
```

### 2. Setting Up Services & DI (`Configure.cs`)
`Configure.cs` is responsible for bootstrapping the application's services. You use `RVRuntimeBuilder.InjectServices()` to register all your components (like your custom services, function registries, etc.) into the Dependency Injection (DI) container.

- **Goal:** Centralize service registration and environment setup.

**Implementation Focus:**
Ensure all your custom classes and services are registered here so they are available when the extension is running.

```csharp
public static RVRuntimeBuilder InjectServices(this RVRuntimeBuilder builder)
{
    builder.Services
        .AddSingleton<IMyCustomService, MyCustomService>() 
        // ... Register other necessary services like FunctionRegistry
        ;
    return builder;
}
```

### 3. Exporting Functionality (`DllEntry.cs`)
`DllEntry.cs` acts as the bridge between your C# logic and the Arma host. You expose functions using the `[ArmaExport(...)]` attribute. This attribute registers your static methods with the runtime, making them callable from Arma scripts.

- **Goal:** Create the interface layer visible to the Arma host.

**Implementation Focus:**
Use `[ArmaExport]` on your static methods. The method signature accepts `in RVMethod method` or `RVMethod method` to receive input and return an `RVResult` to communicate success or failure back to the host.

```csharp
[ArmaExport(RVExport.RVExtensionVersion)]
public static RVResult RVExtensionVersion(in RVMethod method)
{
    // Return fail and Write into in-game Output buffer
    if (!method.HasOutput)
        return method.Fail("Output buffer is null");

    string version = RVRuntime<MyNewExtensionStarter>.Version;

    // Register `version` for Arma
    return method.Ok(version);
}

[ArmaExport(RVExport.RVExtension)]
public static RVResult RVExtension(in RVMethod method)
{
    // Return fail and Write into in-game Output buffer
    if (!method.HasOutput)
        return method.Fail("Output buffer is null");

    // Access services registered in Configure.cs via RVRuntime<T>.ServiceProvider
    var serviceProvider = RVRuntime<MyNewExtensionStarter>.ServiceProvider;
    var myService = serviceProvider.GetRequiredService<IMyCustomService>();
    string result= myService.DoSomething();

    // Write into in-game Output buffer
    return method.Ok(result);
}

//- Direct Passthrough no safety net try-catch (if you prefer more manual works 💪)
/* [ArmaExport(RVExport.RVExtensionArgs)]
internal static int RVExtensionArgs(nint outputPrt, int outputSize, nint functionPtr, nint argsPrt, int argCount)
{
    return -1;
} */
```
