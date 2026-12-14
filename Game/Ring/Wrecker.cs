using Godot;
using WriteOff.Core.Generation;
using WriteOff.Core.Ring;
using WriteOff.Core.Scanning;
using WriteOff.Core.Shuttle;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Ring;

/// <summary>Builds the generated haulers adrift in the ring, by the same rules and art as the bay's ship.</summary>
public sealed class Wrecker
{
    private readonly WreckRules _rules;
    private readonly ShipArt _art;
    private readonly Shipyard _yard;

    public Wrecker(WreckRules rules, ShipArt art)
    {
        _rules = rules;
        _art = art;
        _yard = new Shipyard(rules.Generator, art);
    }

    /// <summary>
    /// The hauler of <paramref name="spot"/>'s seed: one body of all its parts, turned and placed so its middle sits
    /// on the spot, and tumbling there at the spot's spin.
    /// </summary>
    public RingWreck Build(WreckSpot spot)
    {
        var ship = ShipGenerator.Generate(spot.Seed, _rules.Generator);
        var definition = GeneratedShipAssembly.Define(ship, _rules.Generator);
        var wreck = Wreck.Of(ship, definition, _rules.Hazards);
        var basis = new Basis(Vector3.Up, spot.Turn);
        var middle = wreck.Middle.ToGodot();
        var body = new WreckBody
        {
            Name = $"Wreck{spot.Seed}",
            Seed = spot.Seed,
            Transform = new Transform3D(basis, spot.Position.ToGodot() - (basis * middle)),
            Mass = (float)wreck.Mass,
            CenterOfMass = middle,
            AngularVelocity = spot.Spin.ToGodot(),
            Damage = WreckDamage.Of(definition, _rules.Generator.Value, _rules.Tow),
            Crushed = _art.Crushed,
            Thickness = _rules.Tow.CrushedThickness,
        };
        var looks = _yard.Looks();
        foreach (var part in _yard.Assemble(definition, Shipyard.GeneratorFile).Parts)
        {
            PartNodes.Add(body, part, looks.For(part));
        }

        return new RingWreck(wreck, body);
    }
}
