using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of crew remains at the station. The first hauler that carries remains docks. The suit, laid in the
/// mixed chute, is refused: the chute's sign says where it belongs and it is no stock. Laid in the recovery bay, it is
/// the Reserve office's stock at the full fee, and the sign names the crew member when the tape matches the roster.
/// After a hard knock the same suit pays less.
/// </summary>
public partial class RecoveryBaySmoke : Node
{
    // Half a second for the fields to draw the suit in and the signs to read it.
    private const int SettleFrames = 30;

    private readonly RecoveryRule _rule = DataFiles.Load<SortingRules>("sorting.json").RecoveryBay;

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        SmokeGui.SizeWindow(tree);
        await SmokeChecks.PhysicsFrames(tree, 2);
        await Press(tree, "dev_dock_remains_hauler");
        await Press(tree, "dev_remains_to_chute");
        ExpectRefused();
        await Press(tree, "dev_remains_to_recovery_bay");
        ExpectTaken();
        var full = Offer();
        await Press(tree, "dev_remains_struck");
        SmokeChecks.ExpectEqual(Suit().Parts[0].Condition < 1, true, "the suit's condition after a hard knock");
        SmokeChecks.ExpectEqual(Offer(), _rule.Pays(Suit()), "the offer for the suit after a hard knock");
        SmokeChecks.ExpectEqual(Offer() < full, true, "whether a hard knock lowers what the Reserve office pays");
        SmokeChecks.Pass(this);
    }

    private static async Task Press(SceneTree tree, string action)
    {
        await SmokeChecks.Tap(tree, action);
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
    }

    private void ExpectRefused()
    {
        var sign = Bay.Drops.Reports.OfType<ChuteReport>().Single().SignWith(Stockroom.Empty);
        var refused = sign.Contains("only the recovery bay takes");
        SmokeChecks.ExpectEqual(refused, true, $"whether the chute sign {sign} refuses");
        SmokeChecks.ExpectEqual(Lots().Count, 0, "the lots of remains while the suit lies in the chute");
    }

    private void ExpectTaken()
    {
        var suit = Suit();
        var name = RecoveryRule.NameOf(suit);
        var sign = Bay.Drops.Reports.OfType<RecoveryReport>().Single().Text;
        SmokeChecks.ExpectEqual(Offer(), _rule.Pays(suit), "the full pay for the suit in the recovery bay");
        SmokeChecks.ExpectEqual(
            name is null || sign.Contains($"{name}: identified, handled with care"),
            true,
            $"whether the sign {sign} names {name}");
    }

    private List<StockLot> Lots() =>
        [.. ReportStock.Of(Bay.Drops.Reports).Where(lot => lot.Channel == RecoveryRule.Channel)];

    private double Offer() => Lots().Single().Offer!.Value;

    private Piece Suit() => Bay.Drops.Reports.OfType<RecoveryReport>().Single().Taken.Single();
}
