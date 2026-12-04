# 🟣 "`RVExtensionArgs`"

## What is it ?
It's [RVExtension](RVExtension.md) with char arguments.

Invoke with [callExtension Alternative_Syntax](https://community.bistudio.com/wiki/callExtension#Alternative_Syntax).

```sqf
"my_extension" callExtension ["fnc1", [1, "2", 3]];
```

> [!NOTE]
> All the arguments will be C string. e.g. `true` -> `"true"`<br/>> Using **[RVFeatureFlags.ArgumentNoEscapeString](https://community.bistudio.com/wiki/Extensions?useskin=darkvector#Feature_Flags)** string arguments will not be escaped (double-quoted) and instead passed directly.<br/>Provides significant performance advantage, and removes the need to un-escape the strings after receiving them.

### C++ Reference:

```cpp
__declspec (dllexport) int __stdcall RVExtensionArgs(char *output, unsigned int outputSize, const char *function, const char **argv, unsigned int argc);
```

## 🚩 Worth to Know:

|   Parameter   | What is it ?   |
| ------------- | ------------- |
| ... | Same as [RVExtension](RVExtension.md) |
| `const char **argv` | It's a C++ pointer Array that contains `char` pointers. (it looks something like `0x300` points to `[0x001, 0x002, 0x003]`) |
| `unsigned int argc` | How many arguments (pointers) that `char **argv` Array has. |

## 🖊️ Example:

```csharp
[ArmaExport(RVExport.RVExtensionArgs)]
public static RVResult RVExtensionArgs(in RVMethod method)
{
    if (!method.HasOutput)
        return method.Fail("Output buffer is null");

    //- Get All the arguments into string[]
    string[] allArgs = method.GetArgStringArray();

    //- Parse the first argument into "int"
    if (method.TryParseArg<int>(0, out var parsed))
    {
        //- Return the first number
        return method.Ok($"My first number: {parsed}", code: parsed);
    }

    return method.Ok();
}
```
