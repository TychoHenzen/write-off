using Godot;
using WriteOff.Game.Common;

namespace WriteOff.Game.Ship;

/// <summary>
/// Everything the ship's parts are drawn with. The graybox material of each kind of part is always there. Surfaces
/// and models come from the assets repository by path, and a part falls back to its graybox when its file is missing.
/// A stream the scene finishes itself needs no file.
/// </summary>
[GlobalClass]
public partial class ShipArt : Resource
{
    [Export]
    public Material Frame { get; set; } = null!;

    [Export]
    public Material Plate { get; set; } = null!;

    [Export]
    public Material Component { get; set; } = null!;

    /// <summary>The material path of each material stream's surface, by stream id, such as <c>ferrous</c>.</summary>
    [Export]
    public Godot.Collections.Dictionary<string, string> Surfaces { get; set; } = [];

    /// <summary>The surface of each material stream the scene makes itself, by stream id, in place of a file.</summary>
    [Export]
    public Godot.Collections.Dictionary<string, Material> Finishes { get; set; } = [];

    /// <summary>What a part is drawn with once a hit has crushed it.</summary>
    [Export]
    public Material Crushed { get; set; } = null!;

    /// <summary>The material of each part drawn in a look of its own, by look, such as <c>pipe-fuel</c>.</summary>
    [Export]
    public Godot.Collections.Dictionary<string, Material> Looks { get; set; } = [];

    /// <summary>
    /// The material drawn over a part that carries a mark of the ship's past, by mark, such as <c>Scorched</c>. It
    /// covers the part's own surface in places and lets it show through in others.
    /// </summary>
    [Export]
    public Godot.Collections.Dictionary<string, Material> Marks { get; set; } = [];

    /// <summary>
    /// What a cable whose insulation a fire melted is drawn with, in a shape of its own in place of its box. A piece
    /// that shape does not fit wears the overlay of its mark in <see cref="Marks"/> instead.
    /// </summary>
    [Export]
    public MeltedCableArt? MeltedCable { get; set; }

    /// <summary>
    /// What the fluid that leaked out of a pipe and froze around the leak is drawn with, in a lump of its own at one
    /// spot of the pipe. It reads the pipe's own colour from the mesh.
    /// </summary>
    [Export]
    public Material? FrozenLeak { get; set; }

    /// <summary>The flames of a live cut, as a scene with a <see cref="CutFire"/> at its root.</summary>
    [Export]
    public PackedScene Flames { get; set; } = null!;

    /// <summary>
    /// The air of a blown-out room rushing out of its hole, as a scene with a <see cref="BlowoutJet"/> at its root.
    /// </summary>
    [Export]
    public PackedScene Jet { get; set; } = null!;

    /// <summary>The model of each component that has one, by look or part id, as <see cref="BoxModel"/>s.</summary>
    [Export]
    public Godot.Collections.Dictionary<string, Resource> Models { get; set; } = [];

    /// <summary>The model every frame is drawn with: a girder, which stretches along each beam.</summary>
    [Export]
    public BoxModel? FrameModel { get; set; }
}
