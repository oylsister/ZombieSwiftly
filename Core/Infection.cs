using SwiftlyS2.API.Scripting;
using ZombieSwiftly.Core.Interface;
using ZombieSwiftly.Entities;
using static SwiftlyS2.API.Scripting.Events;

namespace ZombieSwiftly.Core;

public class Infection : IInfection
{
    public void InfectClient(Player client, Player? attacker = null, bool motherzombie = false, bool force = false)
    {
        if (client == null || client.CCSPlayerController() == null)
        {
            Console.WriteLine("InfectClient: Invalid client.");
            return;
        }

        if (Players.PlayerDatas[client.GetSlot()].IsZombie)
        {
            Console.WriteLine($"InfectClient: {client.CCSPlayerController().PlayerName} is already a zombie.");
            return;
        }

        // Set the player as a zombie
        Players.PlayerDatas[client.GetSlot()].IsZombie = true;

        // Optionally, you can set the attacker or mother zombie
        if (attacker != null)
        {
            // Handle attacker logic here if needed
            var fakeDeath = new Event("player_death");
            fakeDeath.SetInt("userid", client.GetSlot());
            fakeDeath.SetInt("attacker", attacker.GetSlot());
            fakeDeath.SetString("weapon", "weapon_knife");

            fakeDeath.FireEvent(false);
        }

        // switch to zombie team
        client.SwitchTeam(Team.T);

        // drop all weapons
        client.GetWeaponManager().RemoveWeapons();

        // give zombie weapons
        client.GetWeaponManager().GiveWeapon("weapon_knife");

        // Additional logic for infection can be added here
        Console.WriteLine($"InfectClient: {client.CCSPlayerController().PlayerName} has been infected.");
    }

    public void HumanizeClient(Player client, bool force)
    {
        if (client == null || client.CCSPlayerController() == null)
        {
            Console.WriteLine("HumanizeClient: Invalid client.");
            return;
        }
        if (!Players.PlayerDatas[client.GetSlot()].IsZombie && !force)
        {
            Console.WriteLine($"HumanizeClient: {client.CCSPlayerController().PlayerName} is not a zombie.");
            return;
        }
        // Set the player as not a zombie
        Players.PlayerDatas[client.GetSlot()].IsZombie = false;

        // switch to human team
        client.SwitchTeam(Team.CT);

        if(force)
        {
            client.GetWeaponManager().GiveWeapon("weapon_elite");
            client.SendMsg(MessageType.Chat, "You have been humanized forcefully.");
        }

        // Additional logic for humanization can be added here
        Console.WriteLine($"HumanizeClient: {client.CCSPlayerController().PlayerName} has been humanized.");
    }
}
