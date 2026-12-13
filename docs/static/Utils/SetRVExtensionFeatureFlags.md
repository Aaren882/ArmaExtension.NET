# 🔷 "`SetRVExtensionFeatureFlags()`"

> [!TIP]
> It's a part of my C++ static library [Link](https://github.com/Aaren882/ArmaExtension.NET/tree/master/Utils).

## What is it ?

Sets the feature flags for the RV extension. [[Example](https://github.com/Aaren882/ArmaExtension.NET/blob/7c98c0546a4357c905adda15e83199bcf8eac13f/src/Example/Service/RVFeatureFlagService.cs#L15-L50)]

#### 🖊️ How to Use:
```csharp
[ArmaExport(RVExport.RVExtension)]
public static RVResult RVExtension(in RVMethod method)
{
    if (!method.HasOutput)
        return method.Fail("Output buffer is null");
    
    //- Set feature flag
    RVRuntime.SetRVExtensionFeatureFlags(RVFeatureFlags.ArgumentNoEscapeString);

    //- Get the RV feature flags -//
    RVFeatureFlags flags = RVRuntime.RVExtensionFeatureFlags;

    //- Print
    return method.Ok($"{flags}"); //- example: "ArgumentNoEscapeString"
}
```
