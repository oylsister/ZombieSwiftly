using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SwiftlyS2.API.Scripting;

namespace ZombieSwiftly.Core.Interface;

public interface IInfection
{
    public void InfectClient(Player client, Player? attacker = null, bool motherzombie = false, bool force = false);
    public void HumanizeClient(Player client, bool force);
}
