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
    public ulong SteamId => ulong.Parse(GetContextItem(ContextItem.SteamId));
    public string FileSource => Encoding.UTF8.GetString(GetContextItem(ContextItem.FileSource));
    public string MissionName => Encoding.UTF8.GetString(GetContextItem(ContextItem.MissionName));
    public string ServerName => Encoding.UTF8.GetString(GetContextItem(ContextItem.ServerName));
    public short RemoteExecutedOwner => short.Parse(GetContextItem(ContextItem.RemoteExecutedOwner));

    /// <summary>
    /// Parses a specific context item from the argument pointers.
    /// </summary>
    /// <param name="contextItem">The specific <see cref="ContextItem"/> to parse (e.g., SteamId, FileSource).</param>
    /// <returns><see cref="ReadOnlySpan"/> of <see cref="byte"/> containing the serialized data for the requested context item.</returns>
    public readonly ReadOnlySpan<byte> GetContextItem(ContextItem contextItem)
    {
        if (argsPtr == nint.Zero) return [];
        if (argsCount < 5)
            throw new IndexOutOfRangeException($"Expected more than 5 arguments, but got {argsCount}.");

        var sourcePtr = (byte**)argsPtr;
        ReadOnlySpan<nint> sourceSpan = new(sourcePtr, argsCount);

        var index = (int)contextItem;
        InputPtrParser ptrParser= new(sourceSpan[index]);

        return ptrParser.AsSpan();
    }

    /// <summary>
    /// Parses all available context items into a complete <see cref="RVExtensionCallContext"/>.
    /// </summary>
    /// <returns><see cref="RVExtensionCallContext"/> containing all parsed context information, or null if parsing fails or is incomplete.</returns>
    public readonly RVExtensionCallContext? ParseFullContext()
    {
        return new(
            SteamId,
            FileSource,
            MissionName,
            ServerName,
            RemoteExecutedOwner
        );
    }
}
