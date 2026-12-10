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

    public PartPalette(ShipArt art)
    {
        _art = art;
        _surfaces = Present(art.Surfaces.Select(entry => KeyValuePair.Create(entry.Key, Surface(entry.Value))));
        _models = Present(
            art.Models.Select(entry => KeyValuePair.Create(entry.Key, (entry.Value as BoxModel)?.Load())));
        _frameModel = art.FrameModel?.Load();
    }

    public Material Surface(Part part, Stream stream) =>
        _art.Looks.TryGetValue(part.Look, out var look) ? look : StreamSurface(stream) ?? Graybox(part.Kind);

    /// <summary>The surface <paramref name="stream"/> has of its own, or null when it has none.</summary>
    public Material? StreamSurface(Stream stream) =>
        _art.Finishes.TryGetValue(stream.Id, out var finish) ? finish : _surfaces.GetValueOrDefault(stream.Id);

    /// <summary>
    /// The material drawn over <paramref name="part"/> for its marks, or null when it carries none or is drawn as a
    /// melted cable, whose own shape shows its mark.
    /// </summary>
    // ASSUMPTION: a part shows its first mark that has a material, because no part carries two marks that have one yet.
    public Material? Mark(Part part) => Melted(part) is null
        ? part.Marks
            .Select(mark => _art.Marks.TryGetValue(mark.ToString(), out var drawn) ? drawn : null)
            .FirstOrDefault(drawn => drawn is not null)
        : null;

    /// <summary>What <paramref name="part"/> is drawn with as a melted cable, or null when it is not one.</summary>
    // A piece of a melted cable cut at a slant is no box any more, so it keeps its box and wears the mark's overlay.
    public MeltedCableArt? Melted(Part part) => _art.MeltedCable is { } melted
        && part.Marks.Contains(PartMark.MeltedInsulation) && MeltedCable.Fits(part.Shape)
            ? melted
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
