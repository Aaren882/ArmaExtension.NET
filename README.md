## 🏠 About

### This Framework provides Light-weight, Safe, Modernized Features.

- Dependency Injection.
- Out bound safety net prevents un-caught exceptions.
- Customizable background Logger.
- Minimal allocation footprints.

`ArmaExtension.NET` is my personal preference how I develop Arma3 extensions.
This tool is published under *MIT license* feel free to contribute or create your own solution.

- 📚 Docs: https://aaren882.github.io/ArmaExtension.NET/
- 📦 NuGet: https://www.nuget.org/packages/ArmaExtension.NET/

## 👀 Development Experience :
> [!NOTE]
> Check [Developing a New Extension](https://aaren882.github.io/ArmaExtension.NET/static/developing-a-new-extension.html) for more details.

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
}
```

---
### ⚙️ Working Features:

| Feature                       | Status  |
|-------------------------------|---------|
| `RVExtension`                 | Fully ✅ |
| `RVExtensionArgs`             | Fully ✅ |
| `RVExtensionContext`          | Fully ✅ |
| `RVExtensionRegisterCallback` | Fully ✅ |
| `RVExtensionVersion`          | Fully ✅ |
| `RVExtensionFeatureFlags`     | Fully ✅ |

### ⚡ Cross Platform:
|        OS       | File extension |
| ------------- | ------------- |
| ✅ **Windows** | ".dll" |
| ✅ **Linux**   | ".so" (🐧 it requires extra setup in your .csproj [example](src/Example/Example.csproj)) |

|     .NET    | Status |
|-------------|---------------|
|   .NET9.0   | Antivirus bitDefender keep bitching me for some reasons. |
|   .NET10    | ✅ Works fine.  |
|   .NET11    | ❔ Well IDK.      |

---

### 🚀 Quick Start: Building and Running an Example

> [!TIP] 
> Check [Latest Releae](https://github.com/Aaren882/ArmaExtension.NET/releases/latest) for the latest Example build.

📫 To test the framework with the provided example, follow these steps:

1.  **Prerequisites:** Ensure you have the necessary  installed.
    - `.NET10` SDK
    - [HEMTT](https://github.com/brettmayson/HEMTT)
2.  **Restore Packages:** Restore all dependencies for the example project:
    ```bash
    dotnet restore src/Example/Example.csproj
    ```
3.  **Build the Project:** Compile the example as AOT (Ahead of Time) Native:
    ```bash
    # Build the Example
    dotnet publish src/Example/Example.csproj -c Release -r win-x64 --self-contained -p:PublishDir=../../
    ```
4.  **Build Addon:** build with hemtt and test on Arma3 🔶 **Disable BattEye**
    ```bash
    hemtt build
    ```
5. **Try example in-game**: 
   ```sqf
   // Open a Debug Console in-game
   "example" callExtension ["SetFlags", ["ContextArgumentsVoidPtr", "ContextNoDefaultCall", "ArgumentNoEscapeString"]]; //- ["ContextArgumentsVoidPtr", "ContextNoDefaultCall", "ArgumentNoEscapeString", 0, 0]
   "example" callExtension "Echooo"; //- "Echooo"
   ```

The primary integration points for a new extension are defined in `Example/DllEntry.cs` (the entry point) and `Example/Configure.cs` (the service setup).

#### Logging Example: (Can be found at `ExampleApp/log/...` of `arma3_x64.exe` directory)
<img width="866" height="342" alt="Logging example" src="https://github.com/user-attachments/assets/4c064ef5-9beb-4d9b-aaa1-f64f00d918cd" />

## License
MIT
