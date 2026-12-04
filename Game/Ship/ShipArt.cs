using Godot;
using WriteOff.Game.Common;

namespace WriteOff.Game.Ship;

/// <summary>
/// Everything the ship's parts are drawn with. The graybox material of each kind of part is always there. Surfaces
/// and models come from the assets repository by path, and a part falls back to its graybox when its file is missing.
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

    /// <summary>The model of each component that has one, by part id, as <see cref="BoxModel"/> resources.</summary>
    [Export]
    public Godot.Collections.Dictionary<string, Resource> Models { get; set; } = [];

    /// <summary>The model every frame is drawn with: a girder, which stretches along each beam.</summary>
    [Export]
    public BoxModel? FrameModel { get; set; }
}
