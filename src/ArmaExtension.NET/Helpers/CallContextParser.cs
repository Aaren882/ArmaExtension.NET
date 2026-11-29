using System.Text;
using ArmaExtension.NET.RV;

namespace ArmaExtension.NET.Helpers;

public unsafe readonly struct CallContextParser(nint argsPtr, int argsCount)
{
    public enum ContextItem : int
    {
        SteamId,
        FileSource,
        MissionName,
        ServerName,
        RemoteExecutedOwner,
    }
    public readonly ulong SteamId => ulong.Parse(GetContextItem(ContextItem.SteamId));
    public readonly ReadOnlySpan<byte> FileSource => GetContextItem(ContextItem.FileSource);
    public readonly ReadOnlySpan<byte> MissionName => GetContextItem(ContextItem.MissionName);
    public readonly ReadOnlySpan<byte> ServerName => GetContextItem(ContextItem.ServerName);
    public readonly short RemoteExecutedOwner => short.Parse(GetContextItem(ContextItem.RemoteExecutedOwner));

    /// <summary>
    /// Parses a specific context item from the argument pointers.
    /// </summary>
    /// <param name="contextItem">The specific <see cref="ContextItem"/> to parse (e.g., SteamId, FileSource).</param>
    /// <returns><see cref="ReadOnlySpan"/> of <see cref="byte"/> containing the serialized data for the requested context item.</returns>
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
    /// Parses all available context items into a complete <see cref="RVExtensionCallContext"/>.
    /// </summary>
    /// <remarks>
    /// This makes additional copied strings.
    /// </remarks>
    /// <returns><see cref="RVExtensionCallContext"/> containing all parsed context information, or null if parsing fails or is incomplete.</returns>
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
