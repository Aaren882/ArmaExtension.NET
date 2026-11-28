using System.Runtime.InteropServices;
using System.Text;
using ArmaExtension.NET.RV;

namespace ArmaExtension.NET;

public partial class ExternalTool
{
    public static string VersionStr = "v1.0.0";
    public static RVFeatureFlags RVExtensionFeatureFlags => RVFeatureFlags.None;
    public static void SetRVExtensionFeatureFlags(RVFeatureFlags flags)
    {
        return;
    }

    /* [LibraryImport("Utils")]
    private static unsafe partial void Version(byte* output, uint outputSize);
    public static unsafe string VersionStr
    {
        get {
            const uint size = 15;
            var buffer = new byte[size].AsSpan<byte>();

            string utilVer;
            fixed (byte* bufferPtr = buffer)
            {
                Version(bufferPtr, (uint)buffer.Length);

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
    public static nint FindRVFunction(nint name) => FindRVFunction(name); */
}
