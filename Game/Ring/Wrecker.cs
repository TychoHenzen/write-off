using System.Linq;
using Godot;
using WriteOff.Core.Field;
using WriteOff.Core.Generation;
using WriteOff.Core.Ring;
using WriteOff.Core.Scanning;
using WriteOff.Core.Shuttle;
using WriteOff.Core.Story;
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
    private readonly FieldTunables _field;
    private readonly StripPricing _pricing;

    public Wrecker(WreckRules rules, ShipArt art, FieldTunables field)
    {
        _rules = rules;
        _art = art;
        _field = field;
        _yard = new Shipyard(rules.Generator, art);
        _pricing = new StripPricing(rules.Generator.Value, _yard.Sorting.Grades);
    }

    /// <summary>The story of the game's world, which the wrecks hold.</summary>
    public StoryWorld World => _yard.World;

    /// <summary>
    /// The wrecker of the data files, which draws with <paramref name="art"/> and holds the story of the world built
    /// from <paramref name="worldSeed"/>.
    /// </summary>
    public static Wrecker Loaded(ShipArt art, int worldSeed)
    {
        var rules = new WreckRules(
            DataFiles.Load<GeneratorTunables>(Shipyard.GeneratorFile),
            DataFiles.Load<ScanTunables>("scanning.json").Hazards,
            DataFiles.Load<TowTunables>("towing.json"));
        var wrecker = new Wrecker(rules, art, DataFiles.Load<FieldTunables>("field.json"));
        wrecker._yard.Reseed(worldSeed);
        return wrecker;
    }

    /// <summary>
    /// The hauler of <paramref name="spot"/>'s seed: one body of all its parts, turned and placed so its middle sits
    /// on the spot, and tumbling there at the spot's spin.
    /// </summary>
    public RingWreck Build(WreckSpot spot)
    {
        var ship = ShipGenerator.Generate(spot.Seed, _rules.Generator) with { Notes = World.NotesOf(spot.Seed) };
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
            Look = new CrushedLook(_art.Crushed, _rules.Tow.CrushedThickness),
            // A wreck the beam cannot tow is worked in the field, where its valuable parts are cut off.
            Strip = _field.TooBig(wreck.Mass) ? FieldStrip.Of(definition, _pricing, _field) : null,
        };
        var looks = _yard.Looks();
        var parts = _yard.Assemble(definition, Shipyard.GeneratorFile).Parts;
        foreach (var part in parts)
        {
            PartNodes.Add(body, part, looks.For(part));
        }

        body.RenderBatches.Build(parts.Select(part => part.Id));
        return new RingWreck(wreck, body);
    }
}
