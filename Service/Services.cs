using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using SwiftlyS2.API;
using static SwiftlyS2.API.Scripting.Weapons;
using SwiftlyS2.API.Scripting;
using ZombieSwiftly.Core.Interface;

namespace ZombieSwiftly.Service;

public class Services : IPluginServiceCollection<ZombieSwiftly>
{
    public void ConfigureServiceCollection(IServiceCollection service)
    {
        service.AddSingleton<IEventHandler>();
        service.AddSingleton<IInfection>();
    }
}
