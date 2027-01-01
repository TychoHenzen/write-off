using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Bay;
using WriteOff.Core.Grappling;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.Core.Tools;
using WriteOff.Game.Common;

namespace WriteOff.Game.Bay;

/// <summary>
/// Fits the bay out for the ship in the jaws, or for none: the ship's nodes, the beams that hold it, and fresh tools,
/// tanks and drop points, so nothing of the ship before it lives on.
/// </summary>
public sealed class Fitting(BreakingBay bay, BayLayout layout, Shipyard yard)
{
    private readonly BeamTunables _beams = DataFiles.Load<BeamTunables>("beams.json");
    private readonly ToolTunables _tools = DataFiles.Load<ToolTunables>("tools.json");
    private readonly GrappleTunables _grapple = DataFiles.Load<GrappleTunables>("grapple.json");
    private TankFarm _tanks = new();

    /// <summary>The docking whose ship the bay is fitted out for, or null while the jaws hold none.</summary>
    public Docking? Docked { get; private set; }

    /// <summary>The last docking the bay was fitted out for, whose pieces may still lie in the bins.</summary>
    public Docking Last { get; private set; } = null!;

    /// <summary>Where each emitter's beam meets the keel of <paramref name="docking"/>, in the ship's frame.</summary>
    public IEnumerable<Vector3> HoldsOf(Docking docking)
    {
        var clamp = layout.BeamSiteFor(docking.Graph).Clamp;
        return _beams.HoldPoints(clamp).Select(hold => bay.Ship.ToLocal(bay.ToGlobal(hold.ToGodot())));
    }

    /// <summary>Shows the ship of <paramref name="docking"/> held by the beams, in place of any ship.</summary>
    public void Fill(Docking docking, StructureGraph? restoredGraph = null)
    {
        // The bins empty with the next ship, so what they hold goes into the station's store of sorted stock first.
        bay.Stores.Track(bay.Stores.Today.Stowed(ReportStock.Of(bay.Drops.Reports)));
        bay.Ship.Build(restoredGraph ?? docking.Graph, yard.Overlay());
        docking.Crush?.Show(bay.Ship);
        bay.Beams.Build(_beams, layout.BeamSiteFor(docking.Graph));
        Refit();
        bay.Hud.ShowShip(docking.Ship.Name, docking.Readout);
        Docked = Last = docking;
    }

    /// <summary>
    /// Takes the ship and every piece of it out of the bay but the pieces <paramref name="kept"/>, and leaves the
    /// emitters waiting. The drop points and the tanks stay.
    /// </summary>
    public void Empty(IReadOnlyCollection<RigidBody3D> kept)
    {
        bay.Ship.Clear(kept);
        bay.Beams.Stand(_beams, layout.ShipOrigin.ToGodot());
        Equip();
        bay.Hud.ShowShip("The jaws are empty", "");
        Docked = null;
    }

    /// <summary>
    /// The Tender takes the sorted stock it paid for: the pieces <see cref="DropPoints.ForSale"/> names and the tank
    /// fluids. The parts the rack refused and the work on the strip bench stay in the bay, to be caught again by the
    /// drop points built anew.
    /// </summary>
    public void EmptyStock()
    {
        bay.Ship.Discard(bay.Drops.ForSale());
        Refit();
    }

    private void Refit()
    {
        _tanks = new TankFarm();
        Equip();
        bay.Drops.Build(yard.Sorting, _tanks, bay.Ship);
    }

    // Fresh tools, which hold nothing of the ship before, on the tanks the bay has.
    private void Equip() =>
        bay.Player.Tools.Configure(new ToolHand(_tools, _grapple, _tanks), yard.ReadoutTerms(), bay.Ship);
}
