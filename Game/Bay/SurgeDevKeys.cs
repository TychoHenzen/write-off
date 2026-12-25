using Godot;
using WriteOff.Core.Tools;
using WriteOff.Game.Common;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Bay;

/// <summary>
/// Two input actions of the debug build that reach the states of example E12 (#152) without a long run of shots.
/// <c>dev_console_powered</c> sets the bridge console to the 80% condition E12 starts from and plugs a power cell into
/// it, and <c>dev_free_console</c> undoes its bolts with the driver, which surges it. They have no key, and
/// <c>Data/controls.json</c> leaves them out, so the help never lists them. A release export frees this node and never
/// has the actions.
/// </summary>
public partial class SurgeDevKeys : Node
{
    private const string Powered = "dev_console_powered";
    private const string Freed = "dev_free_console";

    [Export]
    public ShipView Ship { get; set; } = null!;

    public override void _Ready()
    {
        if (!OS.IsDebugBuild())
        {
            QueueFree();
            return;
        }

        var console = new ConsoleSurge(Ship, DataFiles.Load<ToolTunables>("tools.json"));
        DevKey.AddTo(this, Powered, console.Power);
        DevKey.AddTo(this, Freed, console.Free);
    }
}
