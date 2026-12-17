using Godot;

namespace WriteOff.Game.Shuttle;

/// <summary>
/// The shape of the shuttle's cargo net, in its own frame with the origin at the middle of its floor and the open front
/// toward the pilot (+z): a box of cord mesh with a rim, a dark backing behind the far wall, and parts that rest on
/// the floor in a grid of slots, the row nearest the pilot first.
/// </summary>
public static class NetFrame
{
    /// <summary>How wide a slot is, in metres, which is as big as a part may be in the net.</summary>
    public const float Cell = 0.5f;

    internal const float Cord = 0.035f;
    private const float Margin = 0.08f;
    private const int Across = 3;
    private const int Rows = 4;
    private const int Layers = 2;

    // ASSUMPTION: 24 slots are enough, because the strip fills the 800 kg net with 19 parts of the generated haulers.
    /// <summary>How many parts the net holds inside its box. A part past that stacks above it.</summary>
    public const int Slots = Across * Rows * Layers;

    /// <summary>How wide the net is, in metres.</summary>
    internal const float Width = (Across * Cell) + (2 * Margin);

    /// <summary>How deep the net is, in metres, from the pilot's side to the far wall.</summary>
    internal const float Depth = (Rows * Cell) + (2 * Margin);

    /// <summary>How tall the net is, in metres: its layers of parts and room above them.</summary>
    internal const float Height = (Layers * Cell) + 0.2f;

    /// <summary>The box the net fills, in its own frame.</summary>
    public static Aabb Bounds { get; } = new(new Vector3(-Width / 2, 0, -Depth / 2), new Vector3(Width, Height, Depth));

    /// <summary>Where the sign hangs, in the net's frame: over the top rim at the pilot's side.</summary>
    public static Vector3 SignAt { get; } = new(0, Height + 0.15f, Depth / 2);

    /// <summary>
    /// The dark panel behind the far wall of cord, in <paramref name="material"/>, so the rocks of the ring do not show
    /// through the mesh and the parts stand out against it.
    /// </summary>
    public static MeshInstance3D Backing(Material material) => new()
    {
        Name = "Backing",
        Mesh = new QuadMesh { Size = new Vector2(Width, Height), Material = material },
        Position = new Vector3(0, Height / 2, (-Depth / 2) - Cord),
    };

    /// <summary>
    /// The middle of the <paramref name="index"/>th slot, in the net's frame. The slots fill row by row from the
    /// pilot's side, and a part past the last slot of the floor stacks on top, so no two parts share a slot.
    /// </summary>
    public static Vector3 SlotOf(int index)
    {
        var column = index % Across;
        var row = index / Across % Rows;
        var layer = index / (Across * Rows);
        var corner = new Vector3((-Width / 2) + Margin, Cord, (Depth / 2) - Margin);
        return corner + (new Vector3(column + 0.5f, layer + 0.5f, -(row + 0.5f)) * Cell);
    }
}
