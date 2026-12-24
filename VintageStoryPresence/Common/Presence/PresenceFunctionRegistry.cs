using System;
using System.Collections.Generic;
using System.Linq;
using VintageStoryPresence.Common.Config;
using VintageStoryPresence.Common.Presence.Context;

namespace VintageStoryPresence.Common.Presence;

public static class PresenceFunctionRegistry
{
    
    // stores all comamnds 
    private static readonly Dictionary<string, Func<PresenceContext, string>> Map = new();
    
    // stores only used commands to be reaccessed without reparsed every interval
    private static readonly Dictionary<string, Func<PresenceContext, string>> ActiveMap = new();

    public static void Register(string key, Func<PresenceContext, string> func)
    {
        Map[key] = func;
        PresenceCore.Log.Notification("Registered " + key);
    }

    private static void SetActiveCommands(IEnumerable<string> commands)
    {
        ActiveMap.Clear();

        foreach (string command in commands.Distinct())
        {
            if (Map.TryGetValue(command, out var func))
                ActiveMap[command] = func;
                
                // .Add throws an ArgumentException error when value already exists
                // ActiveMap.Add(command, func);
            else
                PresenceCore.Log.Notification("Command not found: " + command);
        }
    }

    public static void RefreshActiveCommands()
    {
        PresenceConfig config = ConfigManager.Config;
        
        // Resolves and caches currently used commands
        string[] commands =
        [
            config.Details,
            config.State,
            config.LargeImageText,
            config.SmallImageText
        ];
        SetActiveCommands(commands.SelectMany(PresenceResolver.GetCommands));
    }
    
    public static bool TryResolve(string key, PresenceContext context, out string? value)
    {
        if (ActiveMap.TryGetValue(key, out var func))
        {
            value = func(context);
            return true;
        }

        value = null;
        return false;
    }
}