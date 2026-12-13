#  🔷 "`RVExtensionFeatureFlags`"

> [!TIP]
> It's a part of my C++ static library [Link](https://github.com/Aaren882/ArmaExtension.NET/tree/master/Utils).

## What is it ?

Returns the [RVExtensionFeatureFlags](https://community.bistudio.com/wiki/Extensions?useskin=darkvector#Feature_Flags) that are currently using.

#### 🖊️ How to Use:
```csharp
[ArmaExport(RVExport.RVExtension)]
public static RVResult RVExtension(in RVMethod method)
{
    if (!method.HasOutput)
        return method.Fail("Output buffer is null");

    //- Get the RV feature flags -//
    RVFeatureFlags flags = RVRuntime.RVExtensionFeatureFlags;

    //- Print
    return method.Ok($"{flags}"); //- example: "ContextArgumentsVoidPtr, ContextStackTrace"
}
```
