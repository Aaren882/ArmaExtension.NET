using ArmaExtensionTool.RV;

namespace ArmaExtensionTool.Service;

public interface IRVCallbackRegistry
{
    /// <summary>
    /// Sets the <see cref="RVExtensionCallback"/> pointer using the provided <see cref="RVMethod"/>.
    /// </summary>
    /// <param name="method">The <see cref="RVMethod"/> containing the callback pointer.</param>
    /// <returns><see cref="RVResult"/> indicating if the callback pointer was set successfully.</returns>
    RVResult SetCallBackPtr(in RVMethod method);

    /// <summary>
    /// Calling this function pointer from extension will trigger <c>"ExtensionCallback"</c> mission event handler with three user-supplied params.<br/>
    /// MORE --- <see href="https://community.bistudio.com/wiki/Extensions?useskin=darkvector#Callback"/>
    /// </summary>
    /// <param name="name">Make it unique name, for example the extension name, so that other modders can quickly filter out calls from own extensions</param>
    /// <param name="function">make it name of the function the extension sends the result to. <p>(Note: The returned function is just a <c>STRING</c>! So <see href="https://community.bistudio.com/wiki/compile?useskin=darkvector">compile</see> is needed, before using <see href="https://community.bistudio.com/wiki/call?useskin=darkvector">call</see> or <see href="https://community.bistudio.com/wiki/spawn?useskin=darkvector">spawn</see>, to execute it)</p></param>
    /// <param name="data">make it the actual result. You can also format it as an array so it could be parsed by <see href="https://community.bistudio.com/wiki/parseSimpleArray?useskin=darkvector">parseSimpleArray</see>.</param>
    /// <returns><see cref="int"/> the number of available slots in the input buffer left for this frame after your call and can range from 99 to -1.</returns>
    int Callback(string name, string function, string data);
}
