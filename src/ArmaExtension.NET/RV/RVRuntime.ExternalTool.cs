using System.Runtime.InteropServices;
using System.Text;

namespace ArmaExtension.NET.RV;

/// <summary>
/// Provides a static interface to access various Runtime Virtual (RV) utilities and functionality.
/// </summary>
public partial class RVRuntime
{
    /// <summary>
    /// Gets the version string of the external utility library.
    /// </summary>
    [LibraryImport("Utils", EntryPoint="Version")]
    private static unsafe partial void UtilVersion(byte* output, uint outputSize);
    /// <inheritdoc cref="UtilVersion"/>
    public static unsafe string VersionStr
    {
        get {
            const uint size = 15;
            var buffer = new byte[size].AsSpan<byte>();

            string utilVer;
            fixed (byte* bufferPtr = buffer)
            {
                UtilVersion(bufferPtr, (uint)buffer.Length);

                var endIndex = buffer.IndexOf((byte)0);
                var validSpan = endIndex >= 0 ? buffer[..endIndex] : buffer;
                utilVer = Encoding.UTF8.GetString(validSpan);
            }

            return utilVer;
        }
    }

    /// <summary>
    /// Gets the current set of feature flags enabled in the RV extension.
    /// </summary>
    [LibraryImport("Utils")]
    private static unsafe partial RVFeatureFlags GetRVExtensionFeatureFlags();
    /// <inheritdoc cref="GetRVExtensionFeatureFlags"/>
    public static RVFeatureFlags RVExtensionFeatureFlags => GetRVExtensionFeatureFlags();

    /// <summary>
    /// Sets the feature flags for the RV extension.
    /// </summary>
    [LibraryImport("Utils")]
    private static unsafe partial void SetRVExtensionFeatureFlags(ulong flags);
    /// <inheritdoc cref="SetRVExtensionFeatureFlags"/>
    public static void SetRVExtensionFeatureFlags(RVFeatureFlags flags) => SetRVExtensionFeatureFlags((ulong)flags);

    /// <summary>
    /// Finds the address of a function within the RV extension library by name.
    /// </summary>
    [LibraryImport("Utils")]
    private static unsafe partial void* FindRVFunction(byte* name);
    /// <inheritdoc cref="FindRVFunction"/>
    public static nint FindRVFunction(nint name) => FindRVFunction(name);
}
