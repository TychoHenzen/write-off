using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Game.Common;
using Stream = WriteOff.Core.Materials.Material;

namespace WriteOff.Game.Ship;

/// <summary>
/// The ship's art as loaded. A part wears the surface of its main material stream, or its kind's graybox when the
/// stream has none, and may be drawn as a model. Art missing from the assets repository is left out.
/// </summary>
public sealed class PartPalette
{
    private readonly ShipArt _art;
    private readonly Dictionary<string, Material> _surfaces;
    private readonly Dictionary<string, ModelLook> _models;
    private readonly ModelLook? _frameModel;

    public PartPalette(ShipArt art)
    {
        _art = art;
        _surfaces = Present(art.Surfaces.Select(entry => KeyValuePair.Create(entry.Key, Surface(entry.Value))));
        _models = Present(
            art.Models.Select(entry => KeyValuePair.Create(entry.Key, (entry.Value as BoxModel)?.Load())));
        _frameModel = art.FrameModel?.Load();
    }

    public Material Surface(PartKind kind, Stream stream) =>
        _surfaces.TryGetValue(stream.Id, out var own) ? own : Graybox(kind);

    /// <summary>The model <paramref name="part"/> is drawn as, or null to draw its box.</summary>
    // ASSUMPTION: a component's model is found by its part id, because the hand-built hauler names each component
    // once and a part has no type of its own yet.
    public ModelLook? Model(Part part) => _models.TryGetValue(part.Id.Value, out var model)
        ? model
        : part.Kind == PartKind.Frame ? _frameModel : null;

    private static Material? Surface(string path) => ArtFiles.Load<Material>(path);

    private static Dictionary<string, T> Present<T>(IEnumerable<KeyValuePair<string, T?>> entries)
        where T : class =>
        entries.Where(entry => entry.Value is not null).ToDictionary(entry => entry.Key, entry => entry.Value!);

    private Material Graybox(PartKind kind) => kind switch
    {
        PartKind.Frame => _art.Frame,
        PartKind.Plate => _art.Plate,
        PartKind.Component => _art.Component,
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown part kind."),
    };
}
