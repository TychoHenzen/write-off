using Godot;
using WriteOff.Core.Ships;
using WriteOff.Game.Common;

namespace WriteOff.Game.Ship;

/// <summary>
/// The sparks of a surge, one burst for each powered part a cut freed. Bright sparks fly out of the part and fall, and
/// a blue-white flash lights what is around it for a moment. The node stands still in the ship's frame, like
/// <see cref="CutFire"/>, and frees itself once the sparks are gone.
/// </summary>
public partial class SurgeSparks : Node3D
{
    private const float Seconds = 1.2f;
    private const float FlashSeconds = 0.35f;
    private const float FlashEnergy = 6;

    private float _age;
    private OmniLight3D _flash = null!;

    /// <summary>Sets off the sparks of each part that <paramref name="cut"/> surged on <paramref name="ship"/>.
    /// </summary>
    public static void Spark(ShipView ship, Severance cut)
    {
        // ASSUMPTION: the sparks stay where the part hung, in the ship's frame, as the flames of a cut do, because
        // they last about a second.
        foreach (var part in cut.Surged)
        {
            var sparks = new SurgeSparks { Position = ship.Graph.Part(part).Shape.Centroid.ToGodot() };
            CutEffects.Of(ship).AddChild(sparks);
        }
    }

    public override void _Ready()
    {
        AddChild(Shower());
        _flash = new OmniLight3D
        {
            LightColor = new Color(0.7f, 0.85f, 1),
            LightEnergy = FlashEnergy,
            OmniRange = 5,
        };
        AddChild(_flash);
    }

    public override void _PhysicsProcess(double delta)
    {
        _age += (float)delta;
        _flash.LightEnergy = FlashEnergy * Mathf.Max(0, 1 - (_age / FlashSeconds));
        if (_age >= Seconds)
        {
            QueueFree();
        }
    }

    // A single burst of glowing flecks that fly out in every direction and fall in the ship's gravity.
    private static CpuParticles3D Shower() => new()
    {
        Amount = 70,
        Lifetime = Seconds * 0.8,
        OneShot = true,
        Explosiveness = 0.95f,
        UseFixedSeed = true,
        Seed = 152,
        VisibilityAabb = new Aabb(new Vector3(-6, -6, -6), new Vector3(12, 12, 12)),
        LocalCoords = false,
        Mesh = new BoxMesh { Size = new Vector3(0.03f, 0.03f, 0.14f), Material = Glowing() },
        EmissionShape = CpuParticles3D.EmissionShapeEnum.Sphere,
        EmissionSphereRadius = 0.25f,
        Direction = Vector3.Up,
        Spread = 180,
        Gravity = new Vector3(0, -3, 0),
        InitialVelocityMin = 2,
        InitialVelocityMax = 5,
        ScaleAmountMin = 0.6f,
        ScaleAmountMax = 1.6f,
        Emitting = true,
    };

    private static StandardMaterial3D Glowing() => new()
    {
        ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
        AlbedoColor = new Color(1, 0.92f, 0.6f),
    };
}
