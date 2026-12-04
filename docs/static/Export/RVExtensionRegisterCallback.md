# 🟣 "`RVExtensionRegisterCallback`"

## What is it ?
[RVExtensionRegisterCallback](https://community.bistudio.com/wiki/Extensions?useskin=darkvector#Callback) is an entry point for Arma passing in a specific callback method pointer ,so your extension can invoke the callback method that connects to Arma.

### C++ Reference:

```cpp
__declspec (dllexport) void __stdcall RVExtensionRegisterCallback(int(*callbackProc)(char const *name, char const *function, char const *data));
```

## 🚩 Worth to Know:

> [!NOTE]
> This implementation is a "delegation".<br/>
> In C# looks like this 👇 (This framework uses `string` better for C# ecosystem imo.)<br/>
> ```csharp
> public delegate int RVExtensionCallback(
>     string name,
>     string function,
>     string data
> );
> ```

|   Parameter               | What is it ?   |
| -------------             | ------------- |
| `int(*callbackProc)`      | This is the function pointer passed by Arma. Assign it to the delegate `callbackProc` for the extension that can be used later. |
| `char const *name`        | The pointer of your `char[]` which can be read by Arma. |
| `char const *function`    | Same. |
| `char const *data`        | Same. |

## 🖊️ Example:

This framework provides `IRVCallbackRegistry` interface which makes the work easier. [Working Implementation Example](https://github.com/Aaren882/ArmaExtension.NET/blob/master/src/Example/Service/RVCallbackRegistry.cs)

```csharp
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

//- Use Callback like this
[ArmaExport(RVExport.RVExtension)]
public static RVResult RVExtension(in RVMethod method)
{
    if (!method.HasOutput)
        return method.Fail("Output buffer is null");
    
    //- Get "callbackRegistry"
    var callbackRegistry = RVRuntime<DllEntry>
        .ServiceProvider
        .GetRequiredService<IRVCallbackRegistry>();
    
    //- Invoke Callback        
    callbackRegistry.Callback("MyCallBack", "MyCallbackFunction", "[1, 2, 3]");

    return method.Ok("My Extension Invoked.");
}
```
