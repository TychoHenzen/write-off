namespace WriteOff.Core.Generation;

/// <summary>
/// Where a pod is clamped to its host, and its two feeds across the gap. Distances from the middle line are unsigned.
/// </summary>
internal sealed record PodClamp
{
    // How far aft of the pipe feed the power feed crosses, in metres, clear of the valve under that pipe.
    private const float PowerAft = 0.8f;

    public required HullPlan Plan { get; init; }

    public required Room Pod { get; init; }

    public required Room Host { get; init; }

    /// <summary>-1 to port and 1 to starboard.</summary>
    public required int Side { get; init; }

    /// <summary>The outer face of the host's side plate.</summary>
    public required float HostFace { get; init; }

    /// <summary>The outer face of the pod's side plate that looks at the host.</summary>
    public required float PodFace { get; init; }

    // ASSUMPTION: a pod takes power from its host and the fluid of whichever main runs under the floor on its side,
    // and no data, although cargo and drive modules on the spine draw it, because nothing says what a pod is fed
    // with. So a pod's feeds follow the side it hangs on and not the traits of its kind.
    /// <summary>The network of the pipe that feeds the pod.</summary>
    public required NetworkKind Network { get; init; }

    public string PowerFeed => $"power-feed-{Pod.Id}";

    public string PipeFeed => Pipes.Id(Network, Pod);

    /// <summary>The pod's middle ring, under which the pipe feed ends.</summary>
    public RingFrame PipeRing => Pod.Ring(Pod.Shape.Bays / 2);

    public float PipeZ => PipeRing.Z;

    public float PowerZ => PipeZ + PowerAft;

    /// <summary>The pod's front and rear ends, where it is clamped to its host.</summary>
    public IReadOnlyList<PodEnd> Ends =>
        [new(this, Pod.Rings[0], Host.Rings[0]), new(this, Pod.Rings[^1], Host.Rings[^1])];

    /// <summary>The host's side plate the power feed leaves through.</summary>
    public string HostPlate => Plating.SideId(BayAt(Host, PowerZ), Side);

    /// <summary>The pod's side plate the power feed goes in through.</summary>
    public string PodPlate => Plating.SideId(BayAt(Pod, PowerZ), -Side);

    public static PodClamp Of(HullPlan plan, int number)
    {
        var (pod, host) = (plan.Pods[number], plan.Rooms[plan.Hosts[number]]);
        var side = MathF.Sign(pod.Across);
        var fuelSide = MathF.Sign(plan.Tunables.Lines.Fuel.Offset);
        return new PodClamp
        {
            Plan = plan,
            Pod = pod,
            Host = host,
            Side = side,
            HostFace = host.Outer + plan.Thickness,
            PodFace = MathF.Abs(pod.Across) - pod.Outer - plan.Thickness,
            Network = side == fuelSide ? NetworkKind.Fuel : NetworkKind.Coolant,
        };
    }

    private static RoomBay BayAt(Room room, float z) => room.Bays.First(bay => bay.To >= z);
}
