using Godot;
using WriteOff.Core.Grappling;
using WriteOff.Core.Ships;
using WriteOff.Game.Common;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Bay;

/// <summary>
/// Five input actions of the debug build that reach the states of the tear examples (#151) without a long run of
/// shots. <c>dev_console_last_bolt</c> sets the console to the 80% condition E11 starts from and undoes its bolts but
/// the last, so it stays bolted where it stands. <c>dev_tear_console</c> does the same when it has not run, and tears
/// the last bolt through <see cref="Tearing"/>, with the damage the grapple's pull costs, and leaves the console where
/// it hung. <c>dev_pump_arrival_condition</c> sets the pump E12 aims at to the 80% condition it starts from, without
/// moving it or undoing a bolt.
/// <c>dev_bin_intact_electronics</c> and <c>dev_bin_torn_console_electronics</c> each empty the electronics bin,
/// strip a part of 60 kg of electronics on the bench, an untouched one and the torn console, and drop its electronics
/// into the bin, so its sign shows what each pays. They have no key, and <c>Data/controls.json</c> leaves them
/// out, so the help never lists them. A release export frees this node and never has the actions.
/// </summary>
public partial class TearDevKeys : Node
{
    private const string TearConsole = "dev_tear_console";
    private const string IntactElectronics = "dev_bin_intact_electronics";
    private const string TornElectronics = "dev_bin_torn_console_electronics";

    private const string LastBolt = "dev_console_last_bolt";
    private const string PumpArrives = "dev_pump_arrival_condition";

    // ASSUMPTION: the capture tool docks the generated hauler of seed 1. No other console holds 60 kg of electronics
    // like its bridge console. The log terminal of the reactor room holds as much and stands in for an untouched
    // console, because the console can only be torn or whole in one run.
    private static readonly PartId Terminal = new("reactor4-log-terminal-3");

    // Beside the middle of the bench, by 2 m, so a console laid there does not lie in the components an earlier strip
    // left at the middle.
    private static readonly Vector3 Beside = new(0, 0, 2);

    private readonly GrappleTunables _grapple = DataFiles.Load<GrappleTunables>("grapple.json");
    private ElectronicsToBin? _bin;
    private ConsoleBolts? _console;

    [Export]
    public ShipView Ship { get; set; } = null!;

    [Export]
    public DropPoints Drops { get; set; } = null!;

    public override void _Ready()
    {
        if (!OS.IsDebugBuild())
        {
            QueueFree();
            return;
        }

        _bin = new ElectronicsToBin(Ship, Drops);
        _console = new ConsoleBolts(Ship, _grapple);
        DevKey.AddTo(this, LastBolt, _console.LeaveLastBolt);
        DevKey.AddTo(this, TearConsole, _console.TearOut);
        DevKey.AddTo(this, PumpArrives, new PumpArrival(Ship).Arrive);
        DevKey.AddTo(this, IntactElectronics, () => _bin.Strip(Terminal, Vector3.Zero));
        DevKey.AddTo(this, TornElectronics, () => _bin.Strip(ConsoleBolts.Console, Beside));
    }

    public override void _PhysicsProcess(double delta) => _bin?.Step();
}
