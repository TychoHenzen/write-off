using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.Game.Bay;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of the debug inputs the capture tool's <c>tear.json</c> presses, in the generated hauler of seed
/// 1: the electronics bin's sign reads "Worth 240 credits" for an untouched part and "Worth 216 credits" for the torn
/// console, the bridge console is left on its last bolt at 80% and torn to 60%, and <see cref="PumpArrivalCheck"/>
/// checks the pump.
/// </summary>
public partial class TearDevKeysSmoke : Node
{
    // Every bench strip takes 7 to 8 seconds of physics frames, so the clock runs fast, with frames to spare under the
    // 600 the scene gets.
    private const double Speed = 4;
    private const int MostFrames = 900;
    private const string Bin = "electronics_bin";

    private static readonly PartId Terminal = new("reactor4-log-terminal-3");

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        await SmokeChecks.Tap(GetTree(), "dev_bin_intact_electronics");
        await Binned(Terminal);
        ExpectBin("1 piece, 60 kg\n100% electronics, grade A\nWorth 240 credits", "an untouched part's electronics");

        await PumpArrivalCheck.Expect(Bay);

        await ConsoleTearCheck.Expect(Bay);

        await SmokeChecks.Tap(GetTree(), "dev_bin_torn_console_electronics");
        await Binned(ConsoleBolts.Console);
        ExpectBin("1 piece, 60 kg\n100% electronics, grade A\nWorth 216 credits", "the torn console's electronics");
        SmokeChecks.Pass(this);
    }

    private void ExpectBin(string lines, string what)
    {
        var sign = Bay.Drops.GetNode<Label3D>($"{Bin}_sign").Text;
        SmokeChecks.ExpectEqual(sign, $"Electronics bin\n{lines}", $"the sign of the electronics bin with {what}");
    }

    // Runs the clock fast until the bench has stripped the part and the bin holds its electronics, plus half a second
    // for the sign to read them.
    private async Task Binned(PartId whole)
    {
        Engine.TimeScale = Speed;
        for (var frame = 0; frame < MostFrames && !(!Bay.Ship.Graph.Has(whole) && Count() == 1); frame++)
        {
            await SmokeChecks.PhysicsFrames(GetTree(), 1);
        }

        await SmokeChecks.PhysicsFrames(GetTree(), 30);
        Engine.TimeScale = 1;
    }

    private int Count() => DropSmoke.Report<BinReport>(Bay, Bin).Count;
}
