namespace ArmaExtension.NET.RV;

[Flags]
public enum RVFeatureFlags : ulong
{
    None = 0,
    /// <summary>
    /// <see cref="RVExtensionContext" /> takes <c>const void**</c> as argument, instead of the default <c>const char**</c>, and arguments will be passed in their custom types - see <see href="https://community.bistudio.com/wiki/Extensions?useskin=darkvector#Context_Arguments">Context Arguments</see>.
    /// </summary>
    ContextArgumentsVoidPtr = 1UL << 0, // 1

    /// <summary>
    /// <see cref="RVExtensionContext" /> will retrieve a full Stacktrace - see <see href="https://community.bistudio.com/wiki/Extensions?useskin=darkvector#Context">Context</see>.
    /// </summary>
    ContextStackTrace = 1UL << 1, // 2

    /// <summary>
    /// <see cref="RVExtensionContext" /> will not be called automatically.
    /// <br/>It must be manually requested via <see cref="RVExtensionRequestContext" /> (This improves performance when context is not needed).
    /// </summary>
    ContextNoDefaultCall = 1UL << 2, // 4

    /// <summary>
    /// <see cref="RVExtensionArgs" /> string arguments will not be escaped (double-quoted) and instead passed directly.<br/>Provides significant performance advantage, and removes the need to un-escape the strings after receiving them.
    /// </summary>
    ArgumentNoEscapeString = 1UL << 3, // 8
}
