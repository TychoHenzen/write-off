using System;
using System.Globalization;
using System.Linq;
using Godot;
using WriteOff.Core.Shuttle;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;
using WriteOff.Game.Ring;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Smoke;

/// <summary>What the dock check asks of a wreck crushed in tow: the hit before docking, the berth after.</summary>
public static class DockCrushChecks
{
    // ASSUMPTION: the stern of seed 2's hauler is far from the bridge's roof plate that the cut check works, so the
    // hit crushes nothing the lance then slices. The point is in the wreck's frame.
    private static readonly Vector3 Stern = new(0, 0, 20);

    /// <summary>What a hit left of the wreck: how many parts are crushed and what it is worth.</summary>
    public readonly record struct Crushed(int Parts, double Worth);

    /// <summary>Hits <paramref name="wreck"/> at its stern at twice the crush speed, as a rock would.</summary>
    public static Crushed Hit(WreckBody wreck)
    {
        var before = wreck.Damage.Value;
        wreck.Hit(Stern, Vector3.Up, 2 * DataFiles.Load<TowTunables>("towing.json").CrushSpeed);
        SmokeChecks.ExpectAbove(wreck.Damage.Crushed, 0, "the parts the hit crushed");
        SmokeChecks.ExpectBelow((float)wreck.Damage.Value, (float)before, "the wreck's value after the hit");
        return new Crushed(wreck.Damage.Crushed, wreck.Damage.Value);
    }

    /// <summary>
    /// The docked hauler shows the parts the towed body had crushed pressed flat and drawn with
    /// <paramref name="charred"/>, and the HUD's readout gives the value the crush left, not the full one.
    /// </summary>
    public static void ExpectCarried(BreakingBay bay, Material charred, Crushed left)
    {
        var meshes = bay.Ship.Graph.Parts.Select(part => PartNodes.MeshOf(bay.Ship.Bodies.Of(part.Id), part.Id));
        var flat = meshes.Where(mesh => mesh.MaterialOverride == charred).ToList();
        SmokeChecks.ExpectEqual(flat.Count, left.Parts, "the parts of the docked hauler drawn crushed");
        SmokeChecks.ExpectBelow(flat.Max(mesh => mesh.Transform.Basis.Determinant()), 1, "how thick they are drawn");
        var worth = left.Worth.ToString("N0", CultureInfo.InvariantCulture);
        var shown = bay.Hud.Inspection.Text.Contains($"Value: {worth} cr, band", StringComparison.Ordinal);
        SmokeChecks.ExpectEqual(shown, true, $"whether the readout gives the crushed value, {worth} cr");
    }
}
