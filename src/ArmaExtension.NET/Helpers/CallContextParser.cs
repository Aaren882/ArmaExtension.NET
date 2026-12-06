using System.Text;
using ArmaExtension.NET.RV;

namespace ArmaExtension.NET.Helpers;

/// <summary>
/// Provides a parser to extract various context information (e.g., Steam ID, file source, server name)
/// from a raw array of argument pointers passed during an extension call.
/// </summary>
public unsafe readonly struct CallContextParser(nint argsPtr, int argsCount)
{
    private static bool IsVoidPtr => RVRuntime.RVExtensionFeatureFlags.HasFlag(RVFeatureFlags.ContextArgumentsVoidPtr);
    public readonly bool IsValid => argsPtr != nint.Zero && argsCount >= 5;

    /// <summary>
    /// Retrieves the full call context structure, which encapsulates all available Context information.
    /// </summary>
    /// <para>
    /// This context is available only when the function arguments are passed as a void pointer structure
    /// and the necessary feature flags are enabled.
    /// </para>
    /// <value>The <see cref="RVExtensionCallContext.RawContext"/> structure containing all parsed context data.</value>
    /// <exception cref="InvalidOperationException">Thrown when the arguments pointer or count is invalid (e.g., argsPtr is null or argsCount is less than 5).</exception>
    /// <exception cref="InvalidDataException">Thrown when the function arguments are not passed using the void pointer structure, meaning <see cref="RVFeatureFlags.ContextArgumentsVoidPtr"/> is not active.</exception>
    public readonly RVExtensionCallContext.RawContext AsRawContext
    {
        get
        {
            if (!IsValid)
                throw new InvalidOperationException($"The context is not valid (invalid pointer = {argsPtr == nint.Zero}, Invalid Size = {argsCount < 5}).");
            if (!IsVoidPtr)
                throw new InvalidDataException($"Make sure \"{RVFeatureFlags.ContextArgumentsVoidPtr}\" is active.");

            //- Get the void* (Array of pointers) and dereference it as "RawContext"
            var ptr = ((void*)argsPtr);
            return *(RVExtensionCallContext.RawContext*)ptr;
        }
    }

    /// <summary>
    /// The Steam ID of the caller.
    /// </summary>
    public readonly ulong SteamId => IsVoidPtr
        ? AsRawContext.SteamId
        : ulong.Parse(GetContextItem(ContextItem.SteamId));
    /// <summary>
    /// The file or source path where the extension call originated.
    /// </summary>
    public readonly ReadOnlySpan<byte> FileSource => GetContextItem(ContextItem.FileSource);
    /// <summary>
    /// The name of the mission being executed.
    /// </summary>
    public readonly ReadOnlySpan<byte> MissionName => GetContextItem(ContextItem.MissionName);
    /// <summary>
    /// The name of the server hosting the mission.
    /// </summary>
    public readonly ReadOnlySpan<byte> ServerName => GetContextItem(ContextItem.ServerName);
    /// <summary>
    /// The remote owner identifier for the executed call.
    /// </summary>
    public readonly short RemoteExecutedOwner => IsVoidPtr
        ? AsRawContext.RemoteExecutedOwner
        : short.Parse(GetContextItem(ContextItem.RemoteExecutedOwner));

    /// <summary>
    /// Extracts and parses a specific context item from the raw argument pointers.
    /// </summary>
    /// <param name="contextItem">The specific <see cref="ContextItem"/> whose data needs to be extracted (e.g., <see cref="ContextItem.SteamId"/>).</param>
    /// <returns><see cref="ReadOnlySpan{byte}"/> containing the serialized data corresponding to the requested context item. Returns an empty span if the argument pointer is null.</returns>
    private readonly ReadOnlySpan<byte> GetContextItem(ContextItem contextItem)
    {
        if (!IsValid) return [];

        var sourcePtr = (byte**)argsPtr;
        ReadOnlySpan<nint> sourceSpan = new(sourcePtr, argsCount);

        var index = (int)contextItem;
        InputPtrParser ptrParser = new(sourceSpan[index]);
        return ptrParser.AsSpan();
    }

    /// <summary>
    /// Attempts to parse all available context items into a complete <see cref="RVExtensionCallContext"/>.
    /// </summary>
    /// <returns><see cref="RVExtensionCallContext"/> containing all parsed context information, or <c>null</c> if the argument is invalid.</returns>
    /// <remarks>
    /// <para>
    /// This operation involves string decoding and copying the data, which incurs overhead.
    /// </para>
    /// <para>
    /// <b>NOTE -</b> Enable <c>RVFeatureFlags</c>.<see cref="RVFeatureFlags.ContextArgumentsVoidPtr"/> if you want <c>RVExtensionCallContext</c>.<see cref="RVExtensionCallContext.StackTrace"/>.
    /// </para>
    /// </remarks>
    public readonly RVExtensionCallContext? ParseFullContext()
    {
        if (!IsValid) return null;

        //- Parse *void into <RawContext>
        if (IsVoidPtr)
            return AsRawContext.AsCallContext();

        return new(
            SteamId,
            Encoding.UTF8.GetString(FileSource),
            Encoding.UTF8.GetString(MissionName),
            Encoding.UTF8.GetString(ServerName),
            RemoteExecutedOwner,
            null
        );
    }

    /// <summary>
    /// Defines the specific context items available within the function call arguments.
    /// </summary>
    public enum ContextItem : int
    {
        /// <summary>
        /// The unique Steam ID of the caller.
        /// </summary>
        SteamId,
        /// <summary>
        /// The file or source from which the call originated.
        /// </summary>
        FileSource,
        /// <summary>
        /// The name of the mission being executed.
        /// </summary>
        MissionName,
        /// <summary>
        /// The name of the server.
        /// </summary>
        ServerName,
        /// <summary>
        /// The short identifier of the owner if the call was remote.
        /// </summary>
        RemoteExecutedOwner,
    }
}
