# 🟣 "`RVExtensionVersion`"

## What is it ?
Gets called when Arma starts up and loads all extension.

### C++ Reference:
```cpp
__declspec (dllexport) void __stdcall RVExtensionVersion(char *output, unsigned int outputSize);
```

It's perfect to load in static objects in a separate thread so that the extension doesn't needs any separate initialization.  

> [!NOTE]
> `ArmaExtension.NET` uses `Lazy<T>` to get initialized which is thread-safe offloading.

##  🖊️Example:
```csharp

public class DllEntry : IRVRuntimeStarter
{
    public string Version => "v1.0.1";

    [ArmaExport(RVExport.RVExtensionVersion)]
    public static RVResult RVExtensionVersion(in RVMethod method)
    {
        if (!method.HasOutput)
            return method.Fail("Output buffer is null");
    
        //- Print your Version
        var version = RVRuntime<DllEntry>.Version;
        return method.Ok(version);
    
        //- or just print <Version> from .csproj
        // return method.Ok();
    }
}
```

### 🧾 The version will be registered and shown in RPT:
![alt text](../../images/Export/version.png)
