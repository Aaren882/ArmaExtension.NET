# 🏠 Introduction

## 🎈 About
It has been a headache for me that making Arma3 extension with modern C# across different projects.
- Many redundant works.
- Crash the game with nothing to trace.
- Long-ass un-maintainable code grows overtime.
- Complex building workflows for different OS.
- and MORE.

To solve these,  `ArmaExtension.NET` is my personal preference and knowledge of how I develop Arma3 extensions.
- Integrated startup workflow ,but also retains development flexibility.
- Minimal memory footprints.
- Dependency Injection (DI) for unit testing.
- Useful small highly-optimized helpers.
- Safety net for un-caught exceptions.
- and MORE.

### ⚙️ Working Features:

| Feature                       | Status  |
|-------------------------------|---------|
| `RVExtension`                 | Fully ✅ |
| `RVExtensionArgs`             | Fully ✅ |
| `RVExtensionContext`          | Fully ✅ |
| `RVExtensionRegisterCallback` | Fully ✅ |
| `RVExtensionVersion`          | Fully ✅ |
| `RVExtensionFeatureFlags`     | Fully ✅ |

### 🚩 Compatibility:

|     .NET    | Status |
|-------------|---------------|
|   .NET9.0   | Antivirus bitDefender keep bitching me for some reasons. |
|   .NET10    | ✅ Works fine.  |
|   .NET11    | ❔ Well IDK.      |

|        OS       | File extension |
| ------------- | ------------- |
| ✅ **Windows** | ".dll" |
| ✅ **Linux**   | ".so" (🐧 it requires extra setup in your .csproj [example](https://github.com/Aaren882/ArmaExtension.NET/blob/master/src/Example/Example.csproj)) |
| ❔ **MAC**     | STOP PLAYING ON YOUR JOB. |

## 👀 Peeking Example :
> [!NOTE]
> Check [Developing a New Extension](static/developing-a-new-extension.md) for more details.

```csharp
public class MyNewExtensionStarter : IRVRuntimeStarter
{
    public string Version => "1.0.0";

    public void Configure(RVRuntimeBuilder builder)
    {
        // This is where you register all custom logic and services.
        builder.Services.AddSingleton<IMyCustomService, MyCustomService>();
        builder.Services.AddLogging(...);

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
}
```

## License
MIT
