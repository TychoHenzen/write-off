using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Field;
using WriteOff.Core.Shuttle;
using WriteOff.Game.Common;
using WriteOff.Game.Ring;
using WriteOff.Game.Shuttle;
using static WriteOff.Game.Smoke.SmokeChecks;

namespace WriteOff.Game.Smoke;

/// <summary>
/// The steps the scripted checks of the field strip share: flying out to the ring wreck that is too big to tow, and
/// holding the strip control until a part is cut off it into the cargo net.
/// </summary>
public sealed class FieldStripRun(ShuttleHangar hangar, ShuttleNet net)
{
    // The cut takes 3 s of holding, which is 180 frames at 60 a second, and 20 frames are spare.
    private const int CutFrames = 200;
    private const int SettleFrames = 3;

    // The size of the window the checks look through, in pixels.
    private static readonly Vector2I Window = new(1280, 720);

    /// <summary>What the cockpit says now.</summary>
    public string Notice => hangar.Cockpit.Notice.Text;

    /// <summary>Launches the shuttle and stops just over 100 m from the wreck too big to tow.</summary>
    public async Task<WreckBody> Approach(SceneTree tree)
    {
        SmokeGui.SizeWindow(tree, Window);
        await Tap(tree, UiActions.BoardShuttle);
        await Tap(tree, UiActions.LaunchShuttle);
        await hangar.Ring.BuildAsync();
        var towable = hangar.Ring.Bodies[0];
        var big = hangar.Ring.Bodies[1];
        ExpectEqual(towable.Strip is null && big.Strip is not null, true, "which wreck is too big to tow");
        hangar.Craft.Place(big.Middle + new Vector3(0, 20, 105), big.Middle, ShuttleState.Flying);

        await Tap(tree, UiActions.TowLock);
        ExpectEqual(Notice.StartsWith("Too big to tow"), true, $"the beam's refusal {Notice}");
        ExpectEqual(hangar.Craft.TowedMass, 0.0, "the mass in tow");
        return big;
    }

    /// <summary>Holds the strip control until a part is in the net, checking the beam half way, and gives it.</summary>
    public async Task<StripPart> Cut(SceneTree tree, WreckBody wreck)
    {
        Input.ActionPress(UiActions.FieldStrip);
        await PhysicsFrames(tree, CutFrames / 2);
        var point = FieldStripChecks.PartBeingCut(wreck, Notice);
        FieldStripChecks.ExpectSafeTumbleDistance(hangar.Craft, wreck.Middle, point);
        FieldStripChecks.ExpectCutting(hangar.Craft, net.Rig, point);
        await PhysicsFrames(tree, CutFrames / 2);
        Input.ActionRelease(UiActions.FieldStrip);
        await PhysicsFrames(tree, SettleFrames);
        ExpectEqual(net.Net.Held.Count, 1, "the parts in the net after one cut");
        var part = net.Net.Held[0];
        ExpectEqual(wreck.GetNodeOrNull(part.Id) is null, true, $"whether {part.Id} is still on the wreck");
        ExpectAbove((float)net.Net.Mass, 0, "the mass in the net");
        FieldStripChecks.ExpectHitPassesTheCutPart(wreck, point);
        return part;
    }
}
