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
public readonly record struct RVExtensionCallContext(
    ulong steamId,
    string fileSource,
    string missionName,
    string serverName,
    short remoteExecutedOwner
);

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
