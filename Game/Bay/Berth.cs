using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Bay;
using WriteOff.Core.Ships;
using WriteOff.Game.Ring;

namespace WriteOff.Game.Bay;

/// <summary>
/// Where the bay's ship docks. Each docking builds the ship and the beams that hold it and gives the bay fresh tools,
/// tanks and drop points, so nothing of the ship before it lives on. The jaws hold one ship at a time.
/// </summary>
public sealed class Berth
{
    private readonly BreakingBay _bay;

    public Berth(BreakingBay bay, BayLayout layout, Shipyard yard)
    {
        _bay = bay;
        Fitting = new Fitting(bay, layout, yard);
        Yard = yard;
        NextSeed = yard.Generator.Seed;
    }

    /// <summary>The seed of the next hauler docked by key.</summary>
    public int NextSeed { get; set; }

    /// <summary>Where the berth's ships are built.</summary>
    public Shipyard Yard { get; }
    public Fitting Fitting { get; }

    /// <summary>Whether the jaws hold a ship or are drawing a wreck in. The ship's graph is the last shown.</summary>
    public bool Holding { get; private set; }

    /// <summary>Docks the ship in <paramref name="file"/>, or with none the generator file's seed's hauler.</summary>
    public void Dock(string file)
    {
        // ASSUMPTION: the hauler after a hand-built ship is the one of the generator file's seed.
        if (file.Length > 0)
        {
            WreckDraw.AbandonAll(_bay);
            Show(Yard.HandBuilt(file));
            return;
        }

        DockNext();
    }

    /// <summary>Docks the generated hauler of <paramref name="seed"/> in place of the ship in the bay.</summary>
    public void DockSeed(int seed)
    {
        NextSeed = seed;
        DockNext();
    }

    /// <summary>Docks the generated hauler of the next seed in place of the ship in the bay.</summary>
    public void DockNext()
    {
        WreckDraw.AbandonAll(_bay);
        Arrive(Yard.Hauler(NextSeed));
    }

    /// <summary>
    /// The jaws lock onto <paramref name="wreck"/>, a body released in the capture zone, and draw it into the berth.
    /// Its hauler takes the berth when the body has arrived there in the same pose.
    /// </summary>
    public void Receive(WreckBody wreck)
    {
        Holding = true;
        var docking = Yard.Hauler(wreck.Seed, wreck.Damage) with { Crush = wreck.Look };
        _bay.AddChild(WreckDraw.Of(_bay, wreck, docking));
    }

    /// <summary>Where each emitter's beam meets the keel of <paramref name="docking"/>, in the ship's frame.</summary>
    public IEnumerable<Vector3> HoldsOf(Docking docking) => Fitting.HoldsOf(docking);

    /// <summary>Shows the hauler of <paramref name="docking"/> in the berth in place of any ship in it.</summary>
    public void Arrive(Docking docking, StructureGraph? restoredGraph = null)
    {
        Show(docking, restoredGraph);
        NextSeed = docking.Seed + 1;
    }

    /// <summary>The jaws let go of the ship and any wreck on its way in, keeping the pieces <paramref name="kept"/>,
    /// by default those in the drop points' fields. The sorted stock stays.</summary>
    public void Clear(IReadOnlyCollection<RigidBody3D>? kept = null)
    {
        WreckDraw.AbandonAll(_bay);
        Fitting.Empty(kept ?? _bay.Drops.Caught().ToList());
        Holding = false;
    }

    private void Show(Docking docking, StructureGraph? restoredGraph = null)
    {
        Fitting.Fill(docking, restoredGraph);
        Holding = true;
    }
}
