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
    private readonly Dictionary<string, Material> _layers = new(StringComparer.Ordinal);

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
    /// What is drawn over <paramref name="part"/> for its marks: one pass for each mark it carries that has a
    /// material, chained in the order it carries them, or null when there is none. A melted cable's own shape shows
    /// its melted insulation, so that mark has no pass on one.
    /// </summary>
    // ASSUMPTION: a part shows every mark it carries that has a material, so a plate shows its pitting and its ice
    // crust and a scorched plate still shows its scorch under them. Godot does not draw a chain of passes in its
    // order, so each mark's material sets by its render priority which mark lies over which.
    public Material? Mark(Part part)
    {
        var melted = Melted(part) is not null;
        var drawn = part.Marks
            .Where(mark => !(melted && mark == PartMark.MeltedInsulation))
            .Select(mark => mark.ToString())
            .Where(_art.Marks.ContainsKey)
            .Distinct()
            .ToList();
        return drawn.Count == 0 ? null : Layered(drawn);
    }

    /// <summary>The mark each pass of <paramref name="overlay"/> draws, in the order of its passes.</summary>
    public static IEnumerable<string> Drawn(Material? overlay)
    {
        for (var pass = overlay; pass is not null; pass = pass.NextPass)
        {
            yield return pass.ResourceName;
        }
    }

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

    // Parts that carry the same marks share one chain, so a hull of a few hundred plates makes only a few.
    private Material Layered(IReadOnlyList<string> marks)
    {
        var key = string.Join(' ', marks);
        if (!_layers.TryGetValue(key, out var layered))
        {
            layered = marks.Reverse().Aggregate<string, Material?>(null, Pass)!;
            _layers[key] = layered;
        }

        return layered;
    }

    // Each pass is a copy of its mark's material named after the mark, so chaining it never changes what another
    // part wears.
    private Material Pass(Material? next, string mark)
    {
        var pass = (Material)_art.Marks[mark].Duplicate();
        pass.ResourceName = mark;
        pass.NextPass = next;
        return pass;
    }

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
