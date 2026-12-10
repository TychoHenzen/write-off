using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Game.Bay;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of the years the hauler the bay starts with spent adrift in the ring: every plate that faces space
/// is drawn both pitted and crusted with ice, every fuel and coolant pipe is drawn with frozen fluid around it, a plate
/// inside the hull is drawn bare, and the marks lie in a fixed order: ring wear over a fire's scorch, and the pits over
/// the ice, so they show through it.
/// </summary>
public partial class RingWearSmoke : Node
{
    private const int SettleFrames = 5;
    private const string Scorched = nameof(PartMark.Scorched);
    private const string Pitted = nameof(PartMark.Pitted);
    private const string IceCrust = nameof(PartMark.IceCrust);
    private const string FrozenLeak = nameof(PartMark.FrozenLeak);

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        await SmokeChecks.PhysicsFrames(GetTree(), SettleFrames);
        var parts = Bay.Ship.Graph.Parts;
        var outside = parts.Where(part => part.Marks.Contains(PartMark.IceCrust)).ToList();
        var pipes = parts.Where(part => part.Look.StartsWith("pipe-", StringComparison.Ordinal)).ToList();
        var inside = parts.Where(part => part.Kind == PartKind.Plate && part.Marks.Count == 0).ToList();
        SmokeChecks.ExpectAbove(outside.Count, 0, "the plates that face space");
        SmokeChecks.ExpectAbove(pipes.Count, 0, "the fuel and coolant pipes");
        SmokeChecks.ExpectAbove(inside.Count, 0, "the plates inside the hull");
        var worn = Drawn(outside, Pitted, IceCrust);
        SmokeChecks.ExpectEqual(worn, outside.Count, "the outer plates drawn pitted and iced");
        SmokeChecks.ExpectEqual(Drawn(pipes, FrozenLeak), pipes.Count, "the pipes drawn with frozen fluid around them");
        var bare = inside.Count(part => Overlay(part) is null);
        SmokeChecks.ExpectEqual(bare, inside.Count, "the inner plates drawn bare");
        ExpectOrder(Scorched, IceCrust, Pitted);
        SmokeChecks.Pass(this);
    }

    private int Drawn(IEnumerable<Part> parts, params string[] marks) =>
        parts.Count(part => marks.All(PartPalette.Drawn(Overlay(part)).Contains));

    private Material? Overlay(Part part) => PartNodes.MeshOf(Bay.Ship.Bodies.Of(part.Id), part.Id).MaterialOverlay;

    // Godot draws a part's passes by their render priority, lowest first, so each mark here lies over the one before.
    private void ExpectOrder(params string[] bottomUp)
    {
        var priorities = bottomUp.Select(mark => Bay.Ship.Art.Marks[mark].RenderPriority).ToList();
        var rising = priorities.Zip(priorities.Skip(1)).All(pair => pair.First < pair.Second);
        SmokeChecks.ExpectEqual(rising, true, $"the marks drawn bottom up as {string.Join(", ", bottomUp)}");
    }
}
