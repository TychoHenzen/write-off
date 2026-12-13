using System.Collections.Generic;
using Godot;
using WriteOff.Core.Generation;
using WriteOff.Core.Ring;
using WriteOff.Core.Scanning;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Ring;

/// <summary>Builds the generated haulers adrift in the ring, by the same rules and art as the bay's ship.</summary>
public sealed class Wrecker
{
    private readonly GeneratorTunables _generator;
    private readonly IReadOnlyList<HazardTunables> _hazards;
    private readonly Shipyard _yard;

    public Wrecker(GeneratorTunables generator, IReadOnlyList<HazardTunables> hazards, ShipArt art)
    {
        _generator = generator;
        _hazards = hazards;
        _yard = new Shipyard(generator, art);
    }

    /// <summary>
    /// The hauler of <paramref name="spot"/>'s seed: one still body of all its parts, which the shuttle cannot fly
    /// through, turned and placed so its middle sits on the spot.
    /// </summary>
    public RingWreck Build(WreckSpot spot)
    {
        var ship = ShipGenerator.Generate(spot.Seed, _generator);
        var definition = GeneratedShipAssembly.Define(ship, _generator);
        var wreck = Wreck.Of(ship, definition, _hazards);
        var basis = new Basis(Vector3.Up, spot.Turn);
        var body = new StaticBody3D
        {
            Name = $"Wreck{spot.Seed}",
            Transform = new Transform3D(basis, spot.Position.ToGodot() - (basis * wreck.Middle.ToGodot())),
        };
        var looks = _yard.Looks();
        foreach (var part in _yard.Assemble(definition, Shipyard.GeneratorFile).Parts)
        {
            PartNodes.Add(body, part, looks.For(part));
        }

        return new RingWreck(wreck, body);
    }
}
