using System;

namespace VintageStoryPresence.Common.Presence.Context;

public class PresenceContext
{
    public Lazy<string>? PlayerName { get; init; }
    public Lazy<string>? PlayerCount { get; init; }
    public Lazy<string>? PlayerCountFormatted { get; init; }

    public Lazy<string>? GameMode { get; init; }
    
    public Lazy<string>? PlayerMode { get; init; }
    public Lazy<string>? PlayerModeFormatted { get; init; }

}