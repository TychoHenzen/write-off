using System.Numerics;
using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;

namespace WriteOff.Core.Generation;

/// <summary>
/// Clamps each pod to the module beside it, at its front and rear ring: a beam under the floor beams of both, and an
/// arm across the gap between their side plates. Then it runs the pod's feeds across the gap.
/// </summary>
internal static class PodMounts
{
    /// <summary>The look of the power cable that crosses the gap to a pod.</summary>
    public const string PowerLook = "pod-feed";

    // ASSUMPTION: the arm crosses this high above the deck, in metres, below every roof and clear of the power feed.
    private const float ArmHeight = 2.4f;

    public static void Add(ShipDraft draft, HullPlan plan)
    {
        for (var number = 0; number < plan.Pods.Count; number++)
        {
            var clamp = PodClamp.Of(plan, number);
            Grip(draft, plan, clamp, (clamp.Pod.Rings[0], clamp.Host.Rings[0]));
            Grip(draft, plan, clamp, (clamp.Pod.Rings[^1], clamp.Host.Rings[^1]));
            PipeFeed(draft, plan, clamp);
            PowerFeed(draft, plan, clamp);
        }
    }

    private static void Grip(ShipDraft draft, HullPlan plan, PodClamp clamp, (RingFrame Pod, RingFrame Host) rings)
    {
        var id = $"{clamp.Pod.Id}-clamp{rings.Pod.Number}";
        Beam(draft, plan, clamp, rings, $"{id}-beam");
        Arm(draft, plan, clamp, rings.Pod, $"{id}-arm");
    }

    private static void Beam(
        ShipDraft draft, HullPlan plan, PodClamp clamp, (RingFrame Pod, RingFrame Host) rings, string id)
    {
        var frame = clamp.Pod.FrameSize;
        var from = clamp.Side * (clamp.Host.Outer - frame);
        var to = clamp.Pod.Across - (clamp.Side * (clamp.Pod.Outer - frame));
        var box = Span(
            new Vector3(from, plan.FloorBottom - frame, rings.Pod.Z - (frame / 2)),
            new Vector3(to, plan.FloorBottom, rings.Pod.Z + (frame / 2)));
        draft.Add(Stock.Frame(plan, id, box));
        draft.Join(JointKind.Weld, rings.Host.Floor, id);
        draft.Join(JointKind.Weld, id, rings.Pod.Floor);
    }

    private static void Arm(ShipDraft draft, HullPlan plan, PodClamp clamp, RingFrame ring, string id)
    {
        var frame = clamp.Pod.FrameSize;
        var height = plan.DeckLevel + ArmHeight;
        var box = Span(
            new Vector3(clamp.Side * clamp.HostFace, height - (frame / 2), ring.Z - (frame / 2)),
            new Vector3(clamp.Side * clamp.PodFace, height + (frame / 2), ring.Z + (frame / 2)));
        draft.Add(Stock.Frame(plan, id, box));
        var host = clamp.Host.Bays[ring.IsFirst ? 0 : ^1];
        var pod = clamp.Pod.Bays[ring.IsFirst ? 0 : ^1];
        draft.Seam(JointKind.Bolt, Plating.SideId(host, clamp.Side), id);
        draft.Seam(JointKind.Bolt, id, Plating.SideId(pod, -clamp.Side));
    }

    // Under the floor beams from the host's main to the middle of the pod, bolted to the one and clipped to the other.
    private static void PipeFeed(ShipDraft draft, HullPlan plan, PodClamp clamp)
    {
        var line = plan.Tunables.Lines.For(clamp.Network);
        var from = line.Offset + (clamp.Side * line.Size / 2);
        var box = Span(
            new Vector3(from, plan.FloorBottom - line.Size, clamp.PipeZ - (line.Size / 2)),
            new Vector3(clamp.Pod.Across, plan.FloorBottom, clamp.PipeZ + (line.Size / 2)));
        var look = string.Concat(Pipes.LookPrefix, clamp.Network.ToString().ToLowerInvariant());
        draft.Add(Stock.Run(line, clamp.PipeFeed, box) with { Look = look });
        draft.Join(JointKind.Bolt, Pipes.Id(clamp.Network, clamp.Host), clamp.PipeFeed);
        draft.Join(JointKind.Clip, clamp.PipeRing.Floor, clamp.PipeFeed);
    }

    private static void PowerFeed(ShipDraft draft, HullPlan plan, PodClamp clamp)
    {
        var line = plan.Tunables.Lines.Power;
        var (height, half) = (plan.DeckLevel + line.Height, line.Size / 2);
        var box = Span(
            new Vector3(clamp.Side * clamp.HostFace, height - half, clamp.PowerZ - half),
            new Vector3(clamp.Side * clamp.PodFace, height + half, clamp.PowerZ + half));
        draft.Add(Stock.Run(line, clamp.PowerFeed, box) with { Look = PowerLook });
        draft.Join(JointKind.Clip, clamp.HostPlate, clamp.PowerFeed);
        draft.Join(JointKind.Clip, clamp.PowerFeed, clamp.PodPlate);
    }

    // The box between two opposite corners, in either order.
    private static Box Span(Vector3 one, Vector3 other) => Box.Around([one, other]);
}
