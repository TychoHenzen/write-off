using System.Collections.Generic;
using Godot;
using WriteOff.Core.Bay;
using WriteOff.Game.Ring;

namespace WriteOff.Game.Bay;

/// <summary>
/// Where the bay's ship docks. Each docking builds the ship and the beams that hold it and gives the bay fresh tools,
/// tanks and drop points, so nothing of the ship before it lives on. The jaws hold one ship at a time.
/// </summary>
public sealed class Berth
{
    private readonly BreakingBay _bay;
    private readonly Fitting _fitting;
    private int _nextSeed;

    public Berth(BreakingBay bay, BayLayout layout, Shipyard yard)
    {
        _bay = bay;
        _fitting = new Fitting(bay, layout, yard);
        Yard = yard;
        _nextSeed = yard.Generator.Seed;
    }

    /// <summary>Where the berth's ships are built.</summary>
    public Shipyard Yard { get; }

    /// <summary>Whether the jaws hold a ship or are drawing a wreck in. The ship's graph is the last shown.</summary>
    public bool Holding { get; private set; }

    /// <summary>
    /// Docks the hand-built ship in <paramref name="file"/>, or with no file the hauler of the generator file's seed.
    /// </summary>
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
        _nextSeed = seed;
        DockNext();
    }

    /// <summary>Docks the generated hauler of the next seed in place of the ship in the bay.</summary>
    public void DockNext()
    {
        WreckDraw.AbandonAll(_bay);
        Arrive(Yard.Hauler(_nextSeed));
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
    public IEnumerable<Vector3> HoldsOf(Docking docking) => _fitting.HoldsOf(docking);

    /// <summary>Shows the hauler of <paramref name="docking"/> in the berth in place of any ship in it.</summary>
    public void Arrive(Docking docking)
    {
        Show(docking);
        _nextSeed = docking.Seed + 1;
    }

    /// <summary>
    /// The jaws let go: the ship in the bay and any wreck on its way in are gone, but the sorted stock stays.
    /// </summary>
    public void Clear()
    {
        WreckDraw.AbandonAll(_bay);
        _fitting.Empty();
        Holding = false;
    }

    private void Show(Docking docking)
    {
        _fitting.Fill(docking);
        Holding = true;
    }
}
