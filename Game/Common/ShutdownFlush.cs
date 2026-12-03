using System;
using Godot;

namespace WriteOff.Game.Common;

/// <summary>
/// Autoload. Godot's .NET shutdown leaks resources, and can crash, when C# wrappers are still waiting to be finalized.
/// Autoloads are freed after the scene, so as this one goes it finalizes them all while the engine is still up.
/// </summary>
public partial class ShutdownFlush : Node
{
    public override void _Notification(int what)
    {
        if (what == NotificationPredelete)
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }
    }
}
