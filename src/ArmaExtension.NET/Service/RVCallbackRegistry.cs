using ArmaExtension.NET.RV;

namespace ArmaExtension.NET.Service;

public interface IRVCallbackRegistry
{
    /// <summary>
    /// Sets the <see cref="RVExtensionCallback"/> pointer using the provided <see cref="RVMethod"/>.
    /// </summary>
    /// <param name="method">The <see cref="RVMethod"/> containing the callback pointer.</param>
    /// <returns><see cref="RVResult"/> indicating if the callback pointer was set successfully.</returns>
    RVResult SetCallBack(in RVMethod method);

    /// <inheritdoc cref="RVExtensionCallback"/>
    int Callback(string name, string function, string data);
}
