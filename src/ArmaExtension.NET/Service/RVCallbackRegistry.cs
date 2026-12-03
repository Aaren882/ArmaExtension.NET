using ArmaExtension.NET.RV;

namespace ArmaExtension.NET.Service;

/// <summary>
/// Provides an interface for registering and managing callbacks within the Arma Extension .NET environment.
/// It allows setting up specific methods to be called back from the native side.
/// </summary>
public interface IRVCallbackRegistry
{
    /// <summary>
    /// Registers a specific callback method pointer with the RV system.
    /// </summary>
    /// <param name="method">The <see cref="RVMethod"/> instance containing the registered callback pointer.</param>
    /// <remarks>
    /// <para>
    /// This method establishes the connection point for the native side to invoke a managed C# method.
    /// </para>
    /// <para>
    /// <example>
    /// <code>
    ///
    /// //- Quick Example
    /// [ArmaExport(RVExport.RVExtensionRegisterCallback)]
    /// public static RVResult RVExtensionRegisterCallback(in RVMethod method)
    /// {
    ///     var callbackRegistry = RVRuntime&lt;MyExtensionStarter&gt;
    ///         .ServiceProvider
    ///         .GetRequiredService&lt;IRVCallbackRegistry&gt;();
    ///
    ///     return callbackRegistry.SetCallBack(in method);
    /// }
    /// </code>
    /// </example>
    /// </para>
    /// </remarks>
    /// <returns><see cref="RVResult"/> indicating whether the callback pointer was successfully set and registered.</returns>
    RVResult SetCallBack(in RVMethod method);

    /// <inheritdoc cref="RVExtensionCallback"/>
    int Callback(string name, string function, string data);
}
