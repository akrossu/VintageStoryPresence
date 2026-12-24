namespace VintageStoryPresence.Common.Presence;

public static class PresenceCommands
{
    public static void RegisterDefaults()
    {
        PresenceFunctionRegistry.Register("PlayerName",
            context => context.PlayerName.Value);

        PresenceFunctionRegistry.Register("PlayerCount",
            context => context.PlayerCount.Value);
        
        PresenceFunctionRegistry.Register("PlayerCountFormatted",
            context => context.PlayerCountFormatted.Value);

        PresenceFunctionRegistry.Register("PlayerMode",
            context => context.PlayerMode.Value);
        
        PresenceFunctionRegistry.Register("PlayerModeFormatted",
            context => context.PlayerModeFormatted.Value);
        
        PresenceFunctionRegistry.Register("GameMode",
            context => context.GameMode.Value);
    }
}