using ArmaExtension.NET.RV;

namespace ArmaExtension.NET.Service;

/// <summary>
/// Defines the contract for a registry responsible for managing and setting the runtime context for RVMethod calls.
/// </summary>
public interface IRVCallContextRegistry
{
    /// <summary>
    /// Sets the <see cref="RVCallContext"/> based on the provided method.
    /// </summary>
    /// <param name="method">The method instance (<see cref="RVMethod"/>) for which the context needs to be establishedod"/>) for which the context needs to be established.</param>
    /// <remarks>
    /// <para>
    /// This method establishes the connection point for the native side to invoke a managed C# method.
    /// </para>
    /// <para>
    /// <example>
    /// <code>
    /// //- Quick Example
    /// [ArmaExport(RVExport.RVExtensionContext)]
    /// public static RVResult RVExtensionContext(in RVMethod method)
    /// {
    ///     var callContextRegistry = RVRuntime&lt;MyExtensionStarter&gt;
    ///         .ServiceProvider
    ///         .GetRequiredService&lt;RVCallContextRegistry&gt;();
    ///
    ///     return callContextRegistry.SetContext(in method);
    /// }
    /// </code>
    /// </example>
    /// </para>
    /// </remarks>
    /// <returns>A result indicating whether the context was successfully set or if an error occurred during the process occurred during the process.</returns>
    RVResult SetContext(in RVMethod method);
}
