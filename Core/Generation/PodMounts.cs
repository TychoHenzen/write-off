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
    /// <summary>
    /// The look of the power cable that crosses the gap to a pod. It starts as every cable's look does, so what
    /// handles cables takes it too.
    /// </summary>
    public const string PowerLook = "cable-pod-feed";

    // ASSUMPTION: the arm crosses this high above the deck, in metres, below every roof and clear of the power feed.
    private const float ArmHeight = 2.4f;

    public static void Add(ShipDraft draft, HullPlan plan)
    {
        foreach (var clamp in Enumerable.Range(0, plan.Pods.Count).Select(number => PodClamp.Of(plan, number)))
        {
            foreach (var end in clamp.Ends)
            {
                Beam(draft, end);
                Arm(draft, end);
            }

            PipeFeed(draft, clamp);
            PowerFeed(draft, clamp);
        }
    }

    private static void Beam(ShipDraft draft, PodEnd end)
    {
        var (clamp, plan) = (end.Clamp, end.Clamp.Plan);
        var frame = clamp.Pod.FrameSize;
        var from = clamp.Side * (clamp.Host.Outer - frame);
        var to = clamp.Pod.Across - (clamp.Side * (clamp.Pod.Outer - frame));
        var id = $"{end.Id}-beam";
        var box = Span(
            new Vector3(from, plan.FloorBottom - frame, end.Pod.Z - (frame / 2)),
            new Vector3(to, plan.FloorBottom, end.Pod.Z + (frame / 2)));
        draft.Add(Stock.Frame(plan, id, box));
        draft.Join(JointKind.Weld, end.Host.Floor, id);
        draft.Join(JointKind.Weld, id, end.Pod.Floor);
    }

    private static void Arm(ShipDraft draft, PodEnd end)
    {
        var (clamp, plan) = (end.Clamp, end.Clamp.Plan);
        var (frame, height) = (clamp.Pod.FrameSize, plan.DeckLevel + ArmHeight);
        var id = $"{end.Id}-arm";
        var box = Span(
            new Vector3(clamp.Side * clamp.HostFace, height - (frame / 2), end.Pod.Z - (frame / 2)),
            new Vector3(clamp.Side * clamp.PodFace, height + (frame / 2), end.Pod.Z + (frame / 2)));
        draft.Add(Stock.Frame(plan, id, box));
        var at = end.Pod.IsFirst ? 0 : ^1;
        draft.Seam(JointKind.Bolt, Plating.SideId(clamp.Host.Bays[at], clamp.Side), id);
        draft.Seam(JointKind.Bolt, id, Plating.SideId(clamp.Pod.Bays[at], -clamp.Side));
    }

    // Under the floor beams from the host's main to the middle of the pod, bolted to the one and clipped to the other.
    private static void PipeFeed(ShipDraft draft, PodClamp clamp)
    {
        var (plan, line) = (clamp.Plan, clamp.Plan.Tunables.Lines.For(clamp.Network));
        var from = line.Offset + (clamp.Side * line.Size / 2);
        var box = Span(
            new Vector3(from, plan.FloorBottom - line.Size, clamp.PipeZ - (line.Size / 2)),
            new Vector3(clamp.Pod.Across, plan.FloorBottom, clamp.PipeZ + (line.Size / 2)));
        var look = string.Concat(Pipes.LookPrefix, clamp.Network.ToString().ToLowerInvariant());
        draft.Add(Stock.Run(line, clamp.PipeFeed, box) with { Look = look });
        draft.Join(JointKind.Bolt, Pipes.Id(clamp.Network, clamp.Host), clamp.PipeFeed);
        draft.Join(JointKind.Clip, clamp.PipeRing.Floor, clamp.PipeFeed);
    }

    private static void PowerFeed(ShipDraft draft, PodClamp clamp)
    {
        var (plan, line) = (clamp.Plan, clamp.Plan.Tunables.Lines.Power);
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
