using ArmaExtension.NET.RV;

namespace ArmaExtension.NET.Service;

public interface IRVCallContextRegistry
{
    /// <summary>
    /// Gets or sets the call context for RV interactions.
    /// </summary>
    RVExtensionCallContext? RVCallContext { get; set; }

    /// <summary>
    /// Sets the <see cref="RVCallContext"/> based on the provided method.
    /// </summary>
    /// <param name="method">The method whose context should be set.</param>
    /// <returns><see cref="RVResult"/> indicating success or failure of setting the context.</returns>
    RVResult SetContext(in RVMethod method);
}
