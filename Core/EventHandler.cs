using SwiftlyS2.API.Scripting;
using ZombieSwiftly.Core.Interface;
using ZombieSwiftly.Entities;
using static SwiftlyS2.API.Scripting.Events;

namespace ZombieSwiftly.Core;

public class EventHandler(IInfection infect) : IEventHandler
{
    private readonly IInfection _infect = infect;
    public void EventInit()
    {
        AddEventHandler("OnClientPutInServer", OnClientPutInServer);
        AddEventHandler("OnClientDisconnect", OnClientDisconnect);

        AddEventHandler("OnClientCommand", OnClientCommand);
        AddEventHandler("round_start", RoundStart);
        AddEventHandler("round_prestart", RoundPrestart);
        AddEventHandler("round_end", RoundEnd);
        AddEventHandler("round_freeze_end", RoundFreezeEnd);
        AddEventHandler("player_death", PlayerDeath);
        AddEventHandler("player_hurt", PlayerHurt);
        AddEventHandler("player_spawn", PlayerSpawn);

        Console.WriteLine("Event handlers initialized successfully.");
    }

    EventResult OnClientPutInServer(Event @e)
    {
        // Example: Handle a player joining the server
        var player = Generic.GetPlayer(@e.GetInt("playerid"));

        if (player != null)
        {
            PlayerManager.SendMsg(MessageType.Chat, $"{player.CCSPlayerController().PlayerName} has joined the game.");

            Players.PlayerDatas[player.GetSlot()] = new PlayerData();
        }
        return EventResult.Continue;
    }

    EventResult OnClientDisconnect(Event @e)
    {
        // Example: Handle a player disconnecting from the server
        var player = Generic.GetPlayer(@e.GetInt("playerid"));
        if (player != null)
        {
            PlayerManager.SendMsg(MessageType.Chat, $"{player.CCSPlayerController().PlayerName} has left the game.");

            if (Players.PlayerDatas[player.GetSlot()] != null)
            {
                Players.PlayerDatas[player.GetSlot()] = null; // Clear the player data on disconnect
            }
        }
        return EventResult.Continue;
    }

    EventResult OnClientCommand(Event @e)
    {
        // Example: Handle a client command event
        // You can access the command and player from the event data
        // var command = GetPlayer(@e.GetInt("playerid"));
        return EventResult.Continue;
    }

    EventResult RoundStart(Event @e)
    {
        return EventResult.Continue;
    }

    EventResult RoundPrestart(Event @e)
    {
        for (int i = 0; i < PlayerManager.GetPlayerCap(); i++)
        {
            var player = Generic.GetPlayer(i);

            if (player == null)
                continue;

            Players.PlayerDatas[i].IsZombie = false;
            player.SwitchTeam(Team.CT);
        }
        return EventResult.Continue;
    }

    EventResult RoundEnd(Event @e)
    {
        return EventResult.Continue;
    }

    EventResult RoundFreezeEnd(Event @e)
    {
        // initialize infection.
        return EventResult.Continue;
    }

    EventResult PlayerDeath(Event @e)
    {
        return EventResult.Continue;
    }

    EventResult PlayerHurt(Event @e)
    {
        var player = Generic.GetPlayer(@e.GetInt("userid"));
        var attacker = Generic.GetPlayer(@e.GetInt("attacker"));

        PlayerManager.SendMsg(MessageType.Chat, $"{player?.CCSPlayerController().PlayerName} was hurt by {attacker?.CCSPlayerController().PlayerName}. Damage: {@e.GetInt("dmg_health")}");

        if (Players.PlayerDatas[attacker!.GetSlot()].IsZombie && !Players.PlayerDatas[player!.GetSlot()].IsZombie)
        {
            Players.PlayerDatas[player.GetSlot()].IsZombie = true; // Convert player to zombie
            PlayerManager.SendMsg(MessageType.Chat, $"{player.CCSPlayerController().PlayerName} has been turned into a zombie!");
            _infect.InfectClient(player, attacker);
        }

        return EventResult.Continue;
    }

    EventResult PlayerSpawn(Event @e)
    {
        return EventResult.Continue;
    }
}
