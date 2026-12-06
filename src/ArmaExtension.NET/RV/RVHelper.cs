using System.Collections.Immutable;
using System.Runtime.InteropServices;
using System.Text;
using ArmaExtension.NET.Helpers;

namespace ArmaExtension.NET.RV;

/// <summary>
/// <para>
/// Defines the various export functions and lifecycle events exposed by the RV Extension to Arma 3.
/// </para>
/// So the frameworks knows how to export the unmanaged entry.
/// </summary>
public enum RVExport
{
    /// <summary>
    /// Gets called when Arma starts up and loads all extension.
    /// It's perfect to load in static objects in a separate thread so that the extension doesn't need any separate initialization
    /// </summary>
    RVExtensionVersion,

    /// <summary>
    /// The entry point for the default callExtension command.
    /// </summary>
    RVExtension,

    /// <summary>
    /// The entry point for the callExtensionArgs command.
    /// </summary>
    /// <returns>
    ///     numbers
    /// </returns>
    RVExtensionArgs,

    /// <summary>
    /// Register callback for Arma
    /// </summary>
    RVExtensionRegisterCallback,

    /// <summary>
    /// <see cref="RVExtensionContext"/> is called before every <see cref="RVExtension"/>/<see cref="RVExtensionArgs"/> execution, providing context about where the call came from.
    /// </summary>
    /// <remarks>
    /// Using <see href="https://community.bistudio.com/wiki/Extensions?useskin=darkvector#Feature_Flags">Feature Flags</see> can change the number of elements passed, but it does not change their order.
    /// </remarks>
    RVExtensionContext,
}

/// <summary>
/// <see cref="RVExtensionContext"/> is called before every <see cref="RVExtension"/>/<see cref="RVExtensionArgs"/> execution, providing context about where the call came from.<br/>
/// Using <see href="https://community.bistudio.com/wiki/Extensions?useskin=darkvector#Feature_Flags">Feature Flags</see> can change the number of elements passed, but it does not change their order.<br/>
/// MORE --- <see href="https://community.bistudio.com/wiki/Extensions?useskin=darkvector#Context"/>
/// </summary>
public record RVExtensionCallContext(
    ulong steamId,
    string fileSource,
    string missionName,
    string serverName,
    short remoteExecutedOwner,
    RVExtensionCallContext.StackTrace? stackTrace = null
)
{
    /// <summary>
    /// <para>
    /// Represents the unmanaged raw context data passed from the native extension.
    /// </para>
    /// <para>
    /// This struct holds pointers to various pieces of information required for the call context,
    /// which are then parsed into the managed <see cref="RVExtensionCallContext"/> record.
    /// </para>
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public unsafe readonly ref struct RawContext(
        InputPtrParser SteamIdPtr,
        InputPtrParser FileSourcePtr,
        InputPtrParser MissionNamePtr,
        InputPtrParser ServerNamePtr,
        InputPtrParser RemoteExecutedOwnerPtr,
        InputPtrParser StackTracePtr
    )
    {
        public readonly ulong SteamId => SteamIdPtr.Parse<ulong>();
        public readonly ReadOnlySpan<byte> FileSourceSpan => FileSourcePtr.AsSpan();
        public readonly ReadOnlySpan<byte> MissionNameSpan => MissionNamePtr.AsSpan();
        public readonly ReadOnlySpan<byte> ServerNameSpan => ServerNamePtr.AsSpan();
        public readonly short RemoteExecutedOwner => RemoteExecutedOwnerPtr.Parse<short>();
        private readonly StackTrace StackTrace => StackTracePtr.Parse<StackTrace>();

        /// <summary>
        /// Converts the raw pointer-based context into a managed <see cref="RVExtensionCallContext"/> record.
        /// </summary>
        /// <returns>A managed <see cref="RVExtensionCallContext"/> containing the parsed details of the call context.</returns>
        /// <remarks>
        /// This operation involves string decoding and copying the data, which incurs overhead.
        /// </remarks>
        public readonly RVExtensionCallContext AsCallContext()
        {
            return new(
                SteamId,
                Encoding.UTF8.GetString(FileSourceSpan),
                Encoding.UTF8.GetString(MissionNameSpan),
                Encoding.UTF8.GetString(ServerNameSpan),
                RemoteExecutedOwner,
                StackTrace
            );
        }
    };

    [StructLayout(LayoutKind.Sequential)]
    public unsafe readonly struct StackTrace(
        StackTrace.StackTraceLine* StackTraceLines,
        uint LineCount
    )
    {
        /// <summary>
        /// Represents the captured <see cref="StackTraceLine"/> information from the native extension.
        /// </summary>
        /// <value>The captured stack trace data.</value>
        /// <remarks>
        /// This operation involves coping unmanaged data to managed heap.
        /// </remarks>
        public readonly ImmutableArray<StackTraceLine> StackTraceLinesArray
        {
            get
            {
                ReadOnlySpan<StackTraceLine> lines = new(StackTraceLines, (int)LineCount);
                return lines.ToImmutableArray();
            }
        }

        /// <summary>
        /// Represents a single entry in the stack trace, detailing the location of the call in the source file.
        /// </summary>
        /// <param name="lineNumber">Line number in file (before preprocessing if preprocessed with line numbers)</param>
        /// <param name="fileOffset">File offset in bytes from the start of the file (after preprocessing)</param>
        /// <param name="sourceFile">Filepath to the source file</param>
        /// <param name="scopeName">scopeName set on that level</param>
        /// <param name="fileContent">Complete fileContent of the sourceFile (after preprocessing, can be combined with fileOffset to find exact location)</param>
        [StructLayout(LayoutKind.Sequential)]
        public readonly struct StackTraceLine(
            uint lineNumber,
            uint fileOffset,
            InputPtrParser sourceFile,
            InputPtrParser scopeName,
            InputPtrParser fileContent
        )
        {
            public string SourceFile => Encoding.UTF8.GetString(sourceFile.AsSpan());
            public string ScopeName => Encoding.UTF8.GetString(scopeName.AsSpan());
            public string FileContent => Encoding.UTF8.GetString(fileContent.AsSpan());
            public override readonly string ToString()
            {
                return $$"""
                {
                    \"lineNumber\": {{lineNumber}},
                    \"fileOffset\": {{fileOffset}},
                    \"sourceFile\": {{SourceFile}},
                    \"scopeName\": {{ScopeName}},
                    \"fileContent\": {{FileContent}}
                }
                """;
            }
        };
    };
};

/// <summary>
/// Calling this function pointer from extension will trigger <c>"ExtensionCallback"</c> mission event handler with three user-supplied params.<br/>
/// MORE --- <see href="https://community.bistudio.com/wiki/Extensions?useskin=darkvector#Callback"/>
/// </summary>
/// <param name="name">Make it unique name, for example the extension name, so that other modders can quickly filter out calls from own extensions.</param>
/// <param name="function">
/// Make it name of the function the extension sends the result to.
/// <para>
/// (Note: The returned function is just a <c>STRING</c>! So <see href="https://community.bistudio.com/wiki/compile?useskin=darkvector">compile</see> is needed, before using <see href="https://community.bistudio.com/wiki/call?useskin=darkvector">call</see> or <see href="https://community.bistudio.com/wiki/spawn?useskin=darkvector">spawn</see>, to execute it)
/// </para>
/// </param>
/// <param name="data">Make it the actual result. You can also format it as an array so it could be parsed by <see href="https://community.bistudio.com/wiki/parseSimpleArray?useskin=darkvector">parseSimpleArray</see>.</param>
/// <returns>This is the number of available slots in the input buffer left for this frame after your call and can range from 99 to -1.</returns>
public delegate int RVExtensionCallback(
    string name,
    string function,
    string data
);
