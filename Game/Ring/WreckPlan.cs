using System.Collections.Generic;
using Godot;
using WriteOff.Core.Field;
using WriteOff.Core.Ring;
using WriteOff.Core.Scanning;
using WriteOff.Core.Ships;
using WriteOff.Core.Shuttle;
using WriteOff.Game.Common;

namespace WriteOff.Game.Ring;

/// <summary>Managed wreck data generated before any Godot resources or scene nodes are created.</summary>
internal sealed record WreckPlan(
    Wreck Wreck, WreckDamage Damage, FieldStrip? Strip, IReadOnlyList<Part> Parts)
{
    public WreckBody Body(WreckSpot spot, CrushedLook look)
    {
        var basis = new Basis(Vector3.Up, spot.Turn);
        var middle = this.Wreck.Middle.ToGodot();
        return new WreckBody
        {
            Name = $"Wreck{spot.Seed}",
            Seed = spot.Seed,
            Transform = new Transform3D(basis, spot.Position.ToGodot() - (basis * middle)),
            Mass = (float)this.Wreck.Mass,
            CenterOfMass = middle,
            AngularVelocity = spot.Spin.ToGodot(),
            Damage = this.Damage,
            Look = look,
            Strip = this.Strip,
        };
    }
}
