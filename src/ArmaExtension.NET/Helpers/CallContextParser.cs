using System.Text;
using ArmaExtension.NET.RV;

namespace ArmaExtension.NET.Helpers;

/// <summary>
/// Provides a parser to extract various context information (e.g., Steam ID, file source, server name)
/// from a raw array of argument pointers passed during an extension call.
/// </summary>
public unsafe readonly struct CallContextParser(nint argsPtr, int argsCount)
{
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
    /// <summary>
    /// The Steam ID of the caller.
    /// </summary>
    public readonly ulong SteamId => ulong.Parse(GetContextItem(ContextItem.SteamId));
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
    public readonly short RemoteExecutedOwner => short.Parse(GetContextItem(ContextItem.RemoteExecutedOwner));

    /// <summary>
    /// Extracts and parses a specific context item from the raw argument pointers.
    /// </summary>
    /// <param name="contextItem">The specific <see cref="ContextItem"/> whose data needs to be extracted (e.g., <see cref="ContextItem.SteamId"/>).</param>
    /// <returns><see cref="ReadOnlySpan{byte}"/> containing the serialized data corresponding to the requested context item. Returns an empty span if the argument pointer is null.</returns>
    public readonly ReadOnlySpan<byte> GetContextItem(ContextItem contextItem)
    {
        if (argsPtr == nint.Zero) return [];

        var sourcePtr = (byte**)argsPtr;
        ReadOnlySpan<nint> sourceSpan = new(sourcePtr, argsCount);

        var index = (int)contextItem;
        InputPtrParser ptrParser= new(sourceSpan[index]);

        return ptrParser.AsSpan();
    }

    /// <summary>
    /// Attempts to parse all available context items into a complete <see cref="RVExtensionCallContext"/>.
    /// </summary>
    /// <remarks>
    /// This operation involves string decoding and copying the data, which incurs overhead.
    /// </remarks>
    /// <returns><see cref="RVExtensionCallContext"/> containing all parsed context information, or <c>null</c> if the argument pointer is invalid.</returns>
    /// <exception cref="IndexOutOfRangeException">Thrown if the expected number of arguments is less than 5.</exception>
    public readonly RVExtensionCallContext? ParseFullContext()
    {
        if (argsPtr == nint.Zero) return null;
        if (argsCount < 5)
            throw new IndexOutOfRangeException($"Expected more than 5 arguments, but got {argsCount}.");

        return new(
            SteamId,
            Encoding.UTF8.GetString(FileSource),
            Encoding.UTF8.GetString(MissionName),
            Encoding.UTF8.GetString(ServerName),
            RemoteExecutedOwner
        );
    }
}
