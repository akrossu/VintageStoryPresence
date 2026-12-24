using System;
using System.Threading;
using Vintagestory.API.Client;
using Vintagestory.API.Common;

namespace VintageStoryPresence.Common.Presence.Context;

public static class PresenceContextBuilder
{
    
    /// <summary>
    /// Lazy factory builder
    /// Now declare command impl with "x = Lazy(() => {}"
    /// </summary>
    /// <param name="factory"></param>
    /// <returns></returns>
    private static Lazy<T> Lazy<T>(Func<T> factory) => new(factory, LazyThreadSafetyMode.None);
    
    public static PresenceContext BuildContext()
    {
        ICoreAPI? api = PresenceCore.Api;
        ICoreClientAPI? capi = PresenceCore.Capi;
        IWorldAccessor? world = api?.World;
        
        Lazy<int> onlinePlayers = Lazy(() => GetOnlinePlayerCount(world));
        
        return new PresenceContext
        {
            PlayerName = Lazy(() => capi.World.Player.PlayerName),
            
            PlayerCount = Lazy(() => onlinePlayers.Value.ToString()),
            PlayerCountFormatted = Lazy(() => 
                onlinePlayers.Value > 1 ? $"with {onlinePlayers.Value} others" : $"with {onlinePlayers.Value} other"),
            
            PlayerMode = Lazy(() => IsSinglePlayer(capi) ? "Solo" : "Online"),
            PlayerModeFormatted = Lazy(() => GetPlayerModeFormatted(onlinePlayers.Value)),
            
            GameMode = Lazy(() => GetCurrentGameMode(capi))
        };
    }
    
    private static int GetOnlinePlayerCount(IWorldAccessor? world) => 
        world?.AllOnlinePlayers?.Length ?? 0;

    private static bool IsSinglePlayer(ICoreClientAPI? capi) => 
        capi?.IsSinglePlayer ?? false;

    private static string GetCurrentGameMode(ICoreClientAPI? capi) => 
        capi?.World.Player.WorldData.CurrentGameMode.ToString() ?? "no game";

    private static string GetPlayerModeFormatted(int playerCount) => 
        playerCount > 1
            ? $"with {playerCount - 1} {(playerCount > 2 ? "others" : "other")}"
            : "Solo";
}