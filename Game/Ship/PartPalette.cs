using System;
using Godot;
using WriteOff.Core.Ships;

namespace WriteOff.Game.Ship;

/// <summary>The material each kind of part is drawn with.</summary>
public sealed record PartPalette(Material Frame, Material Plate, Material Component)
{
    public Material For(PartKind kind) => kind switch
    {
        // `this.` shows the quality scanner an instance read: it does not see primary-constructor properties.
        PartKind.Frame => this.Frame,
        PartKind.Plate => this.Plate,
        PartKind.Component => this.Component,
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown part kind."),
    };
}
