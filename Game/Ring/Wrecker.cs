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

    private Wrecker(ShipArt art, FieldTunables field, Shipyard yard)
    {
        _rules = new WreckRules(
            yard.Generator,
            DataFiles.Load<ScanTunables>("scanning.json").Hazards,
            DataFiles.Load<TowTunables>("towing.json"));
        _art = art;
        _field = field;
        _yard = yard;
        _pricing = new StripPricing(_rules.Generator.Value, _yard.Sorting.Grades);
    }

    /// <summary>The story of the game's world, which the wrecks hold.</summary>
    public StoryWorld World => _yard.World;

    /// <summary>The wrecker of the data files, using the bay's already established world.</summary>
    public static Wrecker Loaded(ShipArt art, Shipyard yard) =>
        new(art, DataFiles.Load<FieldTunables>("field.json"), yard);

    /// <summary>The hauler at the spot, used by the dump tug when it brings one fresh wreck.</summary>
    public RingWreck Build(WreckSpot spot)
    {
        var plan = Plan(spot);
        var body = plan.Body(spot, new CrushedLook(_art.Crushed, _rules.Tow.CrushedThickness));
        var looks = _yard.Looks();
        foreach (var part in plan.Parts)
        {
            PartNodes.Add(body, part, looks.For(part));
        }

        body.RenderBatches.Build(plan.Parts.Select(part => part.Id));
        return new RingWreck(plan.Wreck, body);
    }

    /// <summary>Generates the plan off-thread and budgets each Godot construction step.</summary>
    public async Task<RingWreck> BuildAsync(WreckSpot spot, Node owner, RingFrameBudget budget)
    {
        var plan = await Task.Run(() => Plan(spot));
        await budget.Checkpoint();
        var body = plan.Body(spot, new CrushedLook(_art.Crushed, _rules.Tow.CrushedThickness));
        body.ProcessMode = Node.ProcessModeEnum.Disabled;
        body.DisableMode = CollisionObject3D.DisableModeEnum.Remove;
        owner.AddChild(body);
        var looks = _yard.Looks();
        await budget.Checkpoint();
        foreach (var section in plan.Parts.Chunk(WreckMeshBatches.PartsPerChunk))
        {
            foreach (var part in section)
            {
                PartNodes.Add(body, part, looks.For(part));
                await budget.Checkpoint();
            }

            // Complete each visible section now, instead of drawing the whole unbatched wreck until its last part.
            await body.RenderBatches.BuildChunkAsync(section.Select(part => part.Id), budget);
        }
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
}
