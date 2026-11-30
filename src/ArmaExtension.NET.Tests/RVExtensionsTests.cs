using Xunit;
using System.Runtime.InteropServices;
using System.Reflection;

namespace ArmaExtension.NET.Tests;

public class RVExtensionsTests : IDisposable
{
    private readonly ExtensionHost _arma;

    public RVExtensionsTests()
    {
        // #NOTE - "ExampleApp/Logs/..." still creates .log
        // Arma 3 naming convention: .dll on Windows, .so on Linux
        string libName = RuntimeInformation.IsOSPlatform(OSPlatform.Windows)
            ? Path.Join(GetTestCsprojPath(), "..", "..", "example_x64.dll")
            : Path.Join(GetTestCsprojPath(), "..", "..", "example_x64.so");

        _arma = new (libName);
    }

    private static string GetTestCsprojPath()
    {
        var assembly = Assembly.GetExecutingAssembly();
        return assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
            .FirstOrDefault(a => a.Key == "ProjectFullPath")?.Value
            ?? throw new InvalidOperationException("Cannot found ProjectFullPath attribute.");
    }

    [Theory]
    [InlineData("RVExtensionFeatureFlags")]
    [InlineData("RVExtensionVersion")]
    [InlineData("RVExtension")]
    [InlineData("RVExtensionArgs")]
    [InlineData("RVExtensionRegisterCallback")]
    public void RequiredArmaExports_Exist(string entryPoint)
    {
        Assert.True(_arma.HasExport(entryPoint), $"Missing Arma 3 entry point: {entryPoint}");
    }

    [Fact]
    public void RVExtensionVersion_ReturnsValidVersionString()
    {
        string version = _arma.CallVersion();
        Assert.False(string.IsNullOrWhiteSpace(version));
        Assert.True(version.Length < 32, "Arma 3 truncates version strings over 32 chars.");
    }

    [Fact]
    public void RVExtensionArgs_ParsesArgumentsAndReturnsExpectedResult()
    {
        // Simulates SQF: "example" callExtension ["SetFlags", ["ContextArgumentsVoidPtr", "ArgumentNoEscapeString", "ArgumentNoEscapeString"]]
        var (code, output) = _arma.CallExtensionArgs("SetFlags", "ContextArgumentsVoidPtr", "ArgumentNoEscapeString", "ArgumentNoEscapeString");
        const string returnFlags = "ContextArgumentsVoidPtr, ArgumentNoEscapeString";

        Assert.Equal(
            new ("MyCallBack", "MyCallbackFunction", $"[{returnFlags}]"),
            ExtensionHost.callbacks[0]
        );
        Assert.Equal(0, code);
        Assert.Equal(returnFlags, output);
    }

    [Fact]
    public void RVExtension_HugeOutput_DoesNotOverflowArmaBuffer()
    {
        // Ensures outputSize and null-terminates properly
        string result = _arma.CallExtension("generate_huge_string");
        Assert.True(result.Length < 10240);
    }

    public void Dispose() => _arma.Dispose();
}
