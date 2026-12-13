using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Game.Common;
using Stream = WriteOff.Core.Materials.Material;

namespace WriteOff.Game.Ship;

/// <summary>
/// The ship's art as loaded. A part wears the material of its look when it has one, else the surface of its main
/// material stream, which the scene finishes itself or the assets repository holds, or its kind's graybox when the
/// stream has neither, and may be drawn as a model. Art missing from the assets repository is left out.
/// </summary>
public sealed class PartPalette
{
    private readonly ShipArt _art;
    private readonly Dictionary<string, Material> _surfaces;
    private readonly Dictionary<string, ModelLook> _models;
    private readonly ModelLook? _frameModel;
    private readonly MarkPasses _marks;

    public PartPalette(ShipArt art)
    {
        _art = art;
        _surfaces = Present(art.Surfaces.Select(entry => KeyValuePair.Create(entry.Key, Surface(entry.Value))));
        _models = Present(
            art.Models.Select(entry => KeyValuePair.Create(entry.Key, (entry.Value as BoxModel)?.Load())));
        _frameModel = art.FrameModel?.Load();
        _marks = new MarkPasses(art.Marks);
    }

    public Material Surface(Part part, Stream stream) =>
        _art.Looks.TryGetValue(part.Look, out var look) ? look : StreamSurface(stream) ?? Graybox(part.Kind);

    /// <summary>The surface <paramref name="stream"/> has of its own, or null when it has none.</summary>
    public Material? StreamSurface(Stream stream) =>
        _art.Finishes.TryGetValue(stream.Id, out var finish) ? finish : _surfaces.GetValueOrDefault(stream.Id);

    /// <summary>
    /// What is drawn over <paramref name="part"/> for its marks: one pass for each mark it carries that has a
    /// material, in the order it carries them, or null when there is none. A melted cable's own shape shows its
    /// melted insulation, so that mark has no pass on one.
    /// </summary>
    // ASSUMPTION: a part shows every mark it carries that has a material, so a plate shows its pitting and its ice
    // crust and a scorched plate still shows its scorch under them.
    public Material? Mark(Part part)
    {
        var melted = Melted(part) is not null;
        var marks = part.Marks
            .Where(mark => !(melted && mark == PartMark.MeltedInsulation))
            .Select(mark => mark.ToString());
        return _marks.For(marks, part.Indoors);
    }

    /// <summary>What <paramref name="part"/> is drawn with as a melted cable, or null when it is not one.</summary>
    // A piece of a melted cable cut at a slant is no box any more, so it keeps its box and wears the mark's overlay.
    public MeltedCableArt? Melted(Part part) => _art.MeltedCable is { } melted
        && part.Marks.Contains(PartMark.MeltedInsulation) && RunLine.Fits(part.Shape)
            ? melted
            : null;

    /// <summary>
    /// What the fluid that froze around <paramref name="part"/>'s leak is drawn with, or null when it is no pipe that
    /// leaked.
    /// </summary>
    public Material? Leak(Part part) => _art.FrozenLeak is { } ice
        && part.Marks.Contains(PartMark.FrozenLeak) && RunLine.Fits(part.Shape)
            ? ice
            : null;

    /// <summary>The model <paramref name="part"/> is drawn as, or null to draw its box.</summary>
    // ASSUMPTION: a component's model is found by its look, or else by its part id, because the hand-built hauler
    // names each component once and its parts have no look.
    public ModelLook? Model(Part part) => _models.TryGetValue(ModelKey(part), out var model)
        ? model
        : part.Kind == PartKind.Frame ? _frameModel : null;

    private static string ModelKey(Part part) => part.Look.Length > 0 ? part.Look : part.Id.Value;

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
