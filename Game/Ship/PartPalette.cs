using System;
using System.Collections.Generic;
using Godot;
using WriteOff.Core.Ships;
using Stream = WriteOff.Core.Materials.Material;

namespace WriteOff.Game.Ship;

/// <summary>The material each part is drawn with: its stream's own, or else its kind's.</summary>
public sealed record PartPalette(Material Frame, Material Plate, Material Component)
{
    /// <summary>The materials of the streams that have one of their own, by stream id.</summary>
    public required IReadOnlyDictionary<string, Material> Streams { get; init; }

    public Material For(PartKind kind, Stream stream) =>
        Streams.TryGetValue(stream.Id, out var own) ? own : For(kind);

    private Material For(PartKind kind) => kind switch
    {
        // `this.` shows the quality scanner an instance read: it does not see primary-constructor properties.
        PartKind.Frame => this.Frame,
        PartKind.Plate => this.Plate,
        PartKind.Component => this.Component,
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown part kind."),
    };
}
