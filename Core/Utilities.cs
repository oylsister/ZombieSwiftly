using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SwiftlyS2.API;
using SwiftlyS2.API.Scripting;
using static SwiftlyS2.API.Scripting.Weapons;

namespace ZombieSwiftly.Core;

public class Utilities
{
    public static bool DropWeapon(Player player, string weaponName)
    {
        if (player == null || player.CCSPlayerController() == null)
        {
            Console.WriteLine("DropWeapon: Invalid player.");
            return false;
        }

        var weapons = player.GetWeaponManager();

        if (weapons == null)
        {
            Console.WriteLine($"DropWeapon: {player.CCSPlayerController().PlayerName} does not have {weaponName}.");
            return false;
        }

        foreach(var weapon in weapons.GetWeapons())
        {
            if(weapon == null || weapon.CBasePlayerWeapon().GetClassname() != weaponName)
                continue; // Skip if the weapon is null or does not match the specified name

            weapon.Drop(); // Drop the weapon
            Console.WriteLine($"DropWeapon: {player.CCSPlayerController().PlayerName} has dropped {weaponName}.");
            return true;
        }

        // Drop the weapon
        Console.WriteLine($"DropWeapon: {player.CCSPlayerController().PlayerName} didn't drop any weapon!");
        return false;
    }
}
