using System.Linq;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Game.Bay;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check that a piece the rescue spares can still be cut apart. Two beams of the hauler's first frame and
/// its first deck, with the console and the battery bank on it, are cut free as one piece and left in a drop point's
/// field. The suit air runs out and the rescue empties the jaws. Cutting the bolts between the beams and the deck then
/// splits the piece into two halves of several parts, and each half must carry the markers of the joints it holds.
/// </summary>
public partial class RescueKeptPieceSmoke : Node
{
    private static readonly PartId Beam = new("ring1-floor");
    private static readonly PartId Deck = new("deck-1");
    private static readonly PartId[] Piece = [Beam, new("ring1-port"), Deck, new("console"), new("battery-bank")];

    // At half a second of play a frame, the rescue comes within the two dozen frames.
    private const double Speed = 30;
    private const int RescueFrames = 24;

    // Half a second for the field to catch the piece.
    private const int SettleFrames = 30;

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        var tree = GetTree();
        await SmokeChecks.PhysicsFrames(tree, 2);
        BaySmoke.Sever(Bay, Bay.Ship.Graph.Joints.Where(joint => Piece.Contains(joint.A) != Piece.Contains(joint.B)));
        DropSmoke.Place(Bay, Deck, DropSmoke.Center(Bay, "parts_rack"));
        await SmokeChecks.PhysicsFrames(tree, SettleFrames);
        SmokeChecks.ExpectEqual(Bay.Drops.Caught().Count(), 1, "the pieces in the drop points' fields");

        await SmokeChecks.Tap(tree, "dev_stores_20_days");
        await SmokeChecks.Tap(tree, "dev_suit_air_low");
        await StationChecks.PlayFast(tree, Speed, RescueFrames);
        SmokeChecks.ExpectEqual(Bay.Berth.Holding, false, "whether the jaws still hold the wreck");

        BaySmoke.Sever(Bay, Bay.Ship.Graph.JointsOf(Deck).Where(joint => joint.Holds(Beam)));
        ExpectMarkers(Beam, 1);
        ExpectMarkers(Deck, 4);
        SmokeChecks.Pass(this);
    }

    // The markers that sit on the body carrying the part: one for each joint the part's half still holds.
    private void ExpectMarkers(PartId part, int expected)
    {
        var body = Bay.Ship.Bodies.Of(part);
        var all = GetTree().GetNodesInGroup(StructureOverlay.MarkerGroup);
        var markers = all.Count(marker => marker.GetParent() == body);
        SmokeChecks.ExpectEqual(markers, expected, $"the joint markers on the piece holding {part}");
    }
}
