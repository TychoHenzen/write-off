using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Generation;
using WriteOff.Core.Geometry;
using WriteOff.Core.Ships;
using WriteOff.Game.Bay;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of the years the hauler the bay starts with spent adrift in the ring: every plate is drawn both
/// pitted and crusted with ice, and both passes know the rooms the plate borders, so they leave bare its surface that
/// faces into one; every fuel and coolant pipe is drawn with frozen fluid around its leak; and the marks lie in a fixed
/// order: ring wear over a fire's scorch, and the pits over the ice, so they show through it. The airlock hatch is
/// the one plate drawn with no marks over it, because its model is a door of its own.
/// </summary>
public partial class RingWearSmoke : Node
{
    private const int SettleFrames = 5;
    private const string Scorched = nameof(PartMark.Scorched);
    private const string Pitted = nameof(PartMark.Pitted);
    private const string IceCrust = nameof(PartMark.IceCrust);
    private const string HatchLook = "airlock-hatch";

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        await SmokeChecks.PhysicsFrames(GetTree(), SettleFrames);
        var parts = Bay.Ship.Graph.Parts;
        // ASSUMPTION: an engine bell is hot metal, so it wears no pits or ice and the smoke run leaves it out.
        var plates = parts.Where(part => part.Kind == PartKind.Plate && !SkinParts.IsDark(part.Look)).ToList();
        var pipes = parts.Where(part => part.Look.StartsWith("pipe-", StringComparison.Ordinal)).ToList();
        SmokeChecks.ExpectAbove(plates.Count, 0, "the plates");
        SmokeChecks.ExpectAbove(pipes.Count, 0, "the fuel and coolant pipes");
        var hatches = plates.Where(part => part.Look == HatchLook).ToList();
        var worn = plates.Except(hatches).ToList();
        SmokeChecks.ExpectAbove(hatches.Count, 0, "the airlock hatches");
        SmokeChecks.ExpectEqual(
            worn.Count(part => Wears(part, Pitted) && Wears(part, IceCrust)), worn.Count,
            "the plates drawn pitted and iced where they face space");
        SmokeChecks.ExpectEqual(
            hatches.Count(part => Overlay(part) is null), hatches.Count, "the airlock hatches drawn with no marks");
        var wall = plates.Where(part => !SkinParts.Is(part.Id.Value)).ToList();
        var walled = wall.Count(part => part.Indoors.Count > 0);
        SmokeChecks.ExpectEqual(walled, wall.Count, "the plates that border a room");
        SmokeChecks.ExpectEqual(wall.Count < plates.Count, true, "whether skin plates border no room");
        FrozenLeaks.Expect(Bay.Ship, pipes);
        ExpectOrder(Scorched, IceCrust, Pitted);
        SmokeChecks.Pass(this);
    }

    // The part's overlay draws the mark once, in a pass that knows the rooms the part borders.
    private bool Wears(Part part, string mark)
    {
        var passes = MarkPasses.Passes(Overlay(part)).Where(pass => pass.ResourceName == mark).ToList();
        return passes is [ShaderMaterial pass] && Knows(pass, part.Indoors);
    }

    // The pass holds the low and high corner of each of the rooms, and no more rooms.
    private static bool Knows(ShaderMaterial pass, IReadOnlyList<Box> rooms) =>
        pass.GetShaderParameter(PassIndoors.Count).AsInt32() == rooms.Count
        && Holds(pass, PassIndoors.Low, rooms.Select(room => room.Center - (room.Size / 2)))
        && Holds(pass, PassIndoors.High, rooms.Select(room => room.Center + (room.Size / 2)));

    private static bool Holds(ShaderMaterial pass, string uniform, IEnumerable<System.Numerics.Vector3> corners)
    {
        var wanted = corners.ToList();
        return pass.GetShaderParameter(uniform).AsVector3Array().Take(wanted.Count)
            .Select(corner => new System.Numerics.Vector3(corner.X, corner.Y, corner.Z))
            .SequenceEqual(wanted);
    }

    private Material? Overlay(Part part) => PartNodes.MeshOf(Bay.Ship.Bodies.Of(part.Id), part.Id).MaterialOverlay;

    // Godot draws a part's passes by their render priority, lowest first, so each mark here lies over the one before.
    private void ExpectOrder(params string[] bottomUp)
    {
        var priorities = bottomUp.Select(mark => Bay.Ship.Art.Marks[mark].RenderPriority).ToList();
        var rising = priorities.Zip(priorities.Skip(1)).All(pair => pair.First < pair.Second);
        SmokeChecks.ExpectEqual(rising, true, $"the marks drawn bottom up as {string.Join(", ", bottomUp)}");
    }
}
