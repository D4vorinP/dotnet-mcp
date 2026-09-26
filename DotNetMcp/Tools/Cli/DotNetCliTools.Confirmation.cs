namespace DotNetMcp;

public sealed partial class DotNetCliTools
{
    internal const string ConfirmDestructiveEnvironmentVariable = "DOTNET_MCP_CONFIRM_DESTRUCTIVE";

    /// <summary>
    /// Whether to ask before Clean or a solution Remove. An agent-driven client answers such a question only by
    /// stopping for its user, so DOTNET_MCP_CONFIRM_DESTRUCTIVE=false (or 0) lets the action run unasked.
    /// </summary>
    internal static bool ShouldConfirmDestructive(bool clientSupportsElicitation, string? setting)
        => clientSupportsElicitation && setting?.Trim().ToLowerInvariant() is not ("false" or "0");
}
