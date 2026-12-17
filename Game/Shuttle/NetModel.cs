using Godot;
using WriteOff.Core.Field;

namespace WriteOff.Game.Shuttle;

/// <summary>
/// The shuttle's cargo net as the pilot sees it through the cockpit window: a box of cord mesh ahead of the nose, with
/// a sign that says what it holds, and in it a lit mesh for each part the net holds. A part cut off a wreck flies from
/// the hull into the net with a glow and a trail, and stays there for the rest of the flight, until the shuttle lands
/// and the net is emptied.
/// </summary>
public partial class NetModel : Node3D
{
    // A part's flight outlasts a cut by this many seconds, so the next part is cut before the last one lands.
    // ASSUMPTION: 0.3 s is enough that the order of two nodes in a frame never leaves a moment with no part in flight.
    private const double Overlap = 0.3;

    private CargoNet _held = null!;
    private double _seconds;

    /// <summary>The material of the net's cords.</summary>
    [Export]
    public Material Cord { get; set; } = null!;

    /// <summary>The material of the dark panel behind the net's far wall.</summary>
    [Export]
    public Material Backing { get; set; } = null!;

    /// <summary>The material laid over each part in the net, which lights it.</summary>
    [Export]
    public Material Lit { get; set; } = null!;

    /// <summary>The glow of a part in flight: a ball of light, which the trail repeats.</summary>
    [Export]
    public PackedScene Glow { get; set; } = null!;

    /// <summary>The sign on the net.</summary>
    [Export]
    public Label3D Sign { get; set; } = null!;

    /// <summary>The pilot's eye, which the parts fly in view of.</summary>
    [Export]
    public Node3D Eye { get; set; } = null!;

    /// <summary>The parts the net holds or is taking in.</summary>
    public NetLoad Load { get; } = new();

    /// <summary>
    /// Follows <paramref name="held"/> on the sign, and sets each part to fly for as long as a cut of
    /// <paramref name="cut"/> seconds takes, and a little longer. While the strip control stays held, a part is always
    /// on its way.
    /// </summary>
    public void Follow(CargoNet held, double cut)
    {
        _held = held;
        _seconds = cut + Overlap;
        Sign.Text = held.Sign;
    }

    public override void _Ready()
    {
        AddChild(NetCords.Build(Cord));
        AddChild(NetFrame.Backing(Backing));
        Sign.Position = NetFrame.SignAt;
    }

    public override void _PhysicsProcess(double delta) => Load.Fly(delta);

    /// <summary>Takes <paramref name="mesh"/>, the mesh of a part just cut off a wreck, into the net.</summary>
    public void Take(MeshInstance3D mesh)
    {
        mesh.Reparent(this);
        mesh.MaterialOverlay = Lit;
        var eye = GlobalTransform.AffineInverse() * Eye.GlobalTransform;
        var start = mesh.Transform * mesh.GetAabb().GetCenter();
        var path = new FlightPath(eye, start, NetFrame.SlotOf(Load.Count)) { Seconds = _seconds };
        var flight = new PartFlight(mesh, path, new PartGlow(Glow, this));
        flight.Fly(0);
        Load.Add(flight);
        Sign.Text = _held.Sign;
    }

    /// <summary>Empties the net, as the shuttle's landing does.</summary>
    public void Empty()
    {
        Load.Empty();
        Sign.Text = _held.Sign;
    }
}
