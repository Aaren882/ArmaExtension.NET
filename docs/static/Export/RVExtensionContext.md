# 🟣 "`RVExtensionContext`"

## What is it ?

[RVExtensionContext](https://community.bistudio.com/wiki/Extensions?useskin=darkvector#Context) is called before every [RVExtension](RVExtension.md)/[RVExtensionArgs](RVExtensionArgs.md) execution, providing context about where the call came from.<br/>Using [Feature Flags](https://community.bistudio.com/wiki/Extensions?useskin=darkvector#Feature_Flags) can change the number of elements passed, but it does not change their order.

> Usually you don't need this.
> I only use `steamId`. 🙂

> [!WARNING]
> By default, it lives only on stack.<br/>
> You can make a copy on the heap, so you can look it up later. [[Example](https://github.com/Aaren882/ArmaExtension.NET/blob/1a0f53cac556270978b272bf02f0600bc52cf531/src/Example/Service/RVCallContextRegistry.cs#L6-L17)]

**It looks like this**:
![alt text](../../images/Export/context.png)

### C++ Reference:

```cpp
__declspec (dllexport) void __stdcall RVExtensionContext(const char **argv, unsigned int argc);
```

## 🚩 Worth to Know:

|   Parameter   | What is it ?   |
| ------------- | ------------- |
| `const char **argv` | It's a C++ pointer Array that contains `char` pointers. (it looks something like `0x300` points to `[0x001, 0x002, 0x003]`) |
| `unsigned int argc` | How many arguments (pointers) that `char **argv` Array has. |

### 📦 The Structure:

```cpp
//- C++ struct
struct CallContext
{
    //- ArmaExtension.NET can parse these
    uint64_t steamId; //- 1st argument
    std::string fileSource; //- 2nd argument
    std::string missionName; //- 3rd argument
    std::string serverName; //- 4th argument
    int16_t remoteExecutedOwner; //- 5th argument
    std::vector<StackTraceLine> stackTrace; //- 6th argument
    
    struct StackTraceLine
    {
        // Line number in file (before preprocessing if preprocessed with line numbers)
        uint32_t lineNumber;
        // File offset in bytes from the start of the file (after preprocessing)
        uint32_t fileOffset;
        // Filepath to the source file
        std::string sourceFile;
        // scopeName set on that level
        std::string scopeName;
        // Complete fileContent of the sourceFile (after preprocessing, can be combined with fileOffset to find exact location)
        std::string fileContent;
    };
}
```

## 🖊️Example:

Please check [Working Reference](https://github.com/Aaren882/ArmaExtension.NET/blob/bd9822c0e373a841900d2a99f3247f9e2da9bac8/src/Example/DllEntry.cs#L65).

```csharp
[ArmaExport(RVExport.RVExtensionContext)]
public static RVResult RVExtensionContext(in RVMethod method)
{
    if (!method.HasCallContext)
        return method.Fail("CallContext pointer is null");

    var callContextRegistry = RVRuntime<DllEntry>
        .ServiceProvider
        .GetRequiredService<RVCallContextRegistry>();
        
    //- You can also check the stack traces
    //: Need to Enable "RVFeatureFlags.ContextArgumentsVoidPtr" to view stack traces
    var callContextParser = method.GetCallContextParser();
    var parsedContext = callContextParser.ParseFullContext();
    var stackTraceLines = parsedContext?.stackTrace?.StackTraceLinesArray;
    method.LogInformation($"\"StackTraceLinesArray\" Length: {array?.Length}");
    foreach (var item in array!)
    {
        method.LogInformation($"{item}");
    }

    return callContextRegistry.SetContext(in method);
}
```
