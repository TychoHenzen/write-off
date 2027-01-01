using System.Linq;
using System.Threading.Tasks;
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

    private Wrecker(WreckRules rules, ShipArt art, FieldTunables field, Shipyard yard)
    {
        _rules = rules;
        _art = art;
        _field = field;
        _yard = yard;
        _pricing = new StripPricing(rules.Generator.Value, _yard.Sorting.Grades);
    }

    /// <summary>The story of the game's world, which the wrecks hold.</summary>
    public StoryWorld World => _yard.World;

    /// <summary>The wrecker of the data files, using the bay's already established world.</summary>
    public static Wrecker Loaded(ShipArt art, Shipyard yard)
    {
        var rules = new WreckRules(
            yard.Generator,
            DataFiles.Load<ScanTunables>("scanning.json").Hazards,
            DataFiles.Load<TowTunables>("towing.json"));
        return new Wrecker(rules, art, DataFiles.Load<FieldTunables>("field.json"), yard);
    }

    /// <summary>The hauler at the spot, used by the dump tug when it brings one fresh wreck.</summary>
    public RingWreck Build(WreckSpot spot)
    {
        var plan = Plan(spot);
        var body = Body(spot, plan);
        var looks = _yard.Looks();
        foreach (var part in plan.Parts)
        {
            PartNodes.Add(body, part, looks.For(part));
        }

        body.RenderBatches.Build(plan.Parts.Select(part => part.Id));
        return new RingWreck(plan.Wreck, body);
    }

    /// <summary>Generates the managed plan off the game thread and budgets each actual Godot construction step.</summary>
    public async Task<RingWreck> BuildAsync(WreckSpot spot, Node owner, RingFrameBudget budget)
    {
        var plan = await Task.Run(() => Plan(spot));
        await budget.Checkpoint();
        var body = Body(spot, plan);
        body.ProcessMode = Node.ProcessModeEnum.Disabled;
        body.DisableMode = CollisionObject3D.DisableModeEnum.Remove;
        owner.AddChild(body);
        var looks = _yard.Looks();
        await budget.Checkpoint();
        foreach (var part in plan.Parts)
        {
            PartNodes.Add(body, part, looks.For(part));
            await budget.Checkpoint();
        }

        await body.RenderBatches.BuildAsync(plan.Parts.Select(part => part.Id), budget);
        return new RingWreck(plan.Wreck, body);
    }

    private WreckPlan Plan(WreckSpot spot)
    {
        var ship = ShipGenerator.Generate(spot.Seed, _rules.Generator) with { Notes = World.NotesOf(spot.Seed) };
        var definition = GeneratedShipAssembly.Define(ship, _rules.Generator);
        var wreck = Wreck.Of(ship, definition, _rules.Hazards);
        var damage = WreckDamage.Of(definition, _rules.Generator.Value, _rules.Tow);
        var strip = _field.TooBig(wreck.Mass) ? FieldStrip.Of(definition, _pricing, _field) : null;
        return new WreckPlan(wreck, damage, strip, _yard.Assemble(definition, Shipyard.GeneratorFile).Parts);
    }

    private WreckBody Body(WreckSpot spot, WreckPlan plan)
    {
        var basis = new Basis(Vector3.Up, spot.Turn);
        var middle = plan.Wreck.Middle.ToGodot();
        return new WreckBody
        {
            Name = $"Wreck{spot.Seed}",
            Seed = spot.Seed,
            Transform = new Transform3D(basis, spot.Position.ToGodot() - (basis * middle)),
            Mass = (float)plan.Wreck.Mass,
            CenterOfMass = middle,
            AngularVelocity = spot.Spin.ToGodot(),
            Damage = plan.Damage,
            Look = new CrushedLook(_art.Crushed, _rules.Tow.CrushedThickness),
            Strip = plan.Strip,
        };
    }
}
