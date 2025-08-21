using System.Diagnostics.Tracing;
using SwiftlyS2.API;
using SwiftlyS2.API.Scripting;
using ZombieSwiftly.Core.Interface;

namespace ZombieSwiftly;

public class ZombieSwiftly : Plugin
{
    private readonly IEventHandler _eventHandler;

    public ZombieSwiftly(IEventHandler eventHandler)
    {
        _eventHandler = eventHandler;
    }

    public override void Load()
    {
        Console.WriteLine("Loading ZombieSwiftly plugin...");
        _eventHandler.EventInit();
        Console.WriteLine("ZombieSwiftly plugin loaded successfully.");
        _eventHandler.EventInit();
    }

    public override void Unload()
    {

    }
}
