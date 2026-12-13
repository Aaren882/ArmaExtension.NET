# 🟣 "`RVExtension`"

## What is it ?
The entry point for the default [callExtension](https://community.bistudio.com/wiki/callExtension) command.
  
### C++ Reference:

```cpp
__declspec (dllexport) void __stdcall RVExtension(char *output, unsigned int outputSize, const char *function);
```

## 🚩 Worth to Know:

|   Parameter   | What is it ?   |
| ------------- | ------------- |
| `char *output`  | The `unmanaged` buffer pointer allows us to write data into it. |
| `unsigned int outputSize` | The size of the buffer. This is handled by Arma which we cannot change. |
| `const char *function` | The `unmanaged` buffer pointer that Arma writes the data then we can catch them. |

Please be aware that in C++ `char` is `1 byte` ,but in C# `char` is `2 bytes` (`string` just a `char[]`).

So if parse `char` buffer from C++ to C# `string` ultimately allocates a new `string` on the heap which can create GC if the string is not used anymore.

- 👍 PRO: Good compat for C# env e.g. "Async task", "long live constants"...
- ❌ CON: May create un-necessary GC.

> [!TIP]
> It hurts if your app has massive data pass-through. e.g. Websocket, Telemetric logs...

#### 🖊️Example:
```csharp
private static string? MyConstant;
[ArmaExport(RVExport.RVExtension)]
public static RVResult RVExtension(in RVMethod method)
{
    if (!method.HasOutput)
        return method.Fail("Output buffer is null");

    //- Get the string input -//
    string fncString = method.GetFunctionString();
    MyConstant = fncString;

    //- Printout "MyConstant" in-game
    return method.Ok(MyConstant);
}
```

### High data pass-through work around:

If you want to reduce extra GC, I suggest use `method.GetFunctionBuffer()` which returns a `ReadOnlySpan<byte>` which is equivalent to C++ `char` buffer.

What is **`ReadOnlySpan<byte>`**:
- "Stack-only" wrapper which won't create any GC
- `char*` the buffer pointer from C++.
- Buffer size/length.

> [!TIP]
> It's useful for lookup functions with `switch` or `AlternateLookup<‌ReadOnlySpan<byte>>` ,so you can fire up your functions very fast with no GC.

* 👍 PRO: No additional GC pressure.
* ❌ CON:
  * Very bad C# env compat. e.g. "Async task ❌", "long live constants ❌"...
  * Not beginner friendly, need a while to get used to it.

#### 🖊️Example:
```csharp
private static string SayHi(ReadOnlySpan<byte> span)
{
    return (span) switch
    {
        //- If "span" is equal to "Hi" or "Hello"
        _ when span.SequenceEqual("Hi"u8) || span.SequenceEqual("Hello"u8) => "Hello There ~",
        _ => "How rude..."
    };
}

[ArmaExport(RVExport.RVExtension)]
public static RVResult RVExtension(in RVMethod method)
{
    if (!method.HasOutput)
        return method.Fail("Output buffer is null");

    //- Get the input buffer -//
    ReadOnlySpan<byte> fncBuffer = method.GetFunctionBuffer();
    string response = SayHi(fncBuffer);

    //- Printout "MyConstant" in-game
    return method.Ok(response);
}
```
