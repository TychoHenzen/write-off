using System.Linq;
using System.Threading.Tasks;
using WriteOff.Core.Ring;
using WriteOff.Core.Saves;
using WriteOff.Game.Common;
using WriteOff.Game.Ring;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Saves;

/// <summary>The ring as a save holds it: each wreck as its seed, and what hits and the cutter did to it.</summary>
public static class RingSaves
{
    /// <summary>The ring now, or null while it has not been flown out to.</summary>
    public static SavedRing? Of(RingField ring) =>
        ring.IsBuilt
            ? new SavedRing { NextSeed = ring.NextSeed, Wrecks = [.. ring.Bodies.Select(Of)], Curved = true }
            : null;

    /// <summary>Puts the wrecks of <paramref name="saved"/> into the ring, which builds it first.</summary>
    public static async Task Apply(RingField ring, SavedRing saved)
    {
        var curved = RingSaveMigration.Curved(saved, DataFiles.Load<RingLayout>("ring.json"));
        await ring.RestoreAsync([.. curved.Wrecks.Select(wreck => wreck.Seed)],
            (body, index) => Give(body, curved.Wrecks[index]));

        ring.NextSeed = curved.NextSeed;
    }

    private static SavedWreck Of(WreckBody body) => new()
    {
        Seed = body.Seed,
        Body = BodySaves.Of(body),
        Crushed = body.Damage.CrushedParts,
        Flattened = FlatSaves.Of(body.Look, part => PartNodes.FindMesh(body, part)),
        Strip = body.Strip?.State,
    };

    private static void Give(WreckBody body, SavedWreck saved)
    {
        BodySaves.Give(body, saved.Body);
        body.Damage.CrushedParts = saved.Crushed;
        FlatSaves.Give(body.Look, saved.Flattened);
        foreach (var flat in saved.Flattened)
        {
            body.RenderBatches.Release(flat.Part);
        }

        body.Look.ShowOn(body);
        if (saved.Strip is not { } strip || body.Strip is not { } held)
        {
            return;
        }

        foreach (var cut in held.State.Left.Except(strip.Left))
        {
            WreckParts.Detach(body, cut).QueueFree();
        }

        held.State = strip;
    }
}
