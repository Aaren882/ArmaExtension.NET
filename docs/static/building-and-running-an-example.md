# 🚀 Quick Start: Building and Running an Example

> [!TIP] 
> Check [Latest Releae](https://github.com/Aaren882/ArmaExtension.NET/releases/latest) for the latest compiled Example build.
> To test how it works in actions.

## 📫 To test the framework with the provided example, follow these steps:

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

### 🧾 Logging Example: (Can be found at `ExampleApp/log/...` of `arma3_x64.exe` directory)
<img width="866" height="342" alt="Logging example" src="https://github.com/user-attachments/assets/4c064ef5-9beb-4d9b-aaa1-f64f00d918cd" />
