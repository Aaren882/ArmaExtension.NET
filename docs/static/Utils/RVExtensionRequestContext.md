# 🔷 "`RVExtensionRequestContext()`"

> [!TIP]
> It's a part of my C++ static library [Link](https://github.com/Aaren882/ArmaExtension.NET/blob/7c98c0546a4357c905adda15e83199bcf8eac13f/Utils/main.cpp#L11-L19).

## What is it ?

The Game is exporting a function called `RVExtensionRequestContext` that can be used to request it, it will then call `RVExtensionContext`.

### 📚 Good to Know:
> [!NOTE]
> The [`RVExtensionContext`](../Export/RVExtensionContext.md) execution will be completed when `RVExtensionRequestContext` returns. If the `RVExtensionContext` exported function is not defined, requesting context will have no effect.

The `RVExtensionContext` call will respect the currently set `RVFeatureFlags.ContextNoDefaultCall` ([#Feature Flags](https://community.bistudio.com/wiki/Extensions?useskin=darkvector#Feature_Flags)) can also be called multiple times, with different feature flags.

#### 🖊️ How to Use:

```csharp
[ArmaExport(RVExport.RVExtension)]
public static RVResult RVExtension(in RVMethod method)
{
    if (!method.HasOutput)
        return method.Fail("Output buffer is null");

    //- Request Context -//
    RVRuntime.RVExtensionRequestContext();

    return method.Ok();
}
```
