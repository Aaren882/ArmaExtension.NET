using System.Runtime.InteropServices;
using System.Text;
using ArmaExtension.NET.RV;

namespace ArmaExtension.NET.RV;

public partial class RVRuntime
{
    [LibraryImport("Utils", EntryPoint="Version")]
    private static unsafe partial void UtilVersion(byte* output, uint outputSize);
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

    [LibraryImport("Utils")]
    private static unsafe partial RVFeatureFlags GetRVExtensionFeatureFlags();
    public static RVFeatureFlags RVExtensionFeatureFlags => GetRVExtensionFeatureFlags();

    [LibraryImport("Utils")]
    private static unsafe partial void SetRVExtensionFeatureFlags(ulong flags);
    public static void SetRVExtensionFeatureFlags(RVFeatureFlags flags) => SetRVExtensionFeatureFlags((ulong)flags);

    [LibraryImport("Utils")]
    private static unsafe partial void* FindRVFunction(byte* name);
    public static nint FindRVFunction(nint name) => FindRVFunction(name);
}
