using System;
using System.Linq;
using System.Threading.Tasks;
using WriteOff.Core.Saves;
using WriteOff.Core.Story;
using WriteOff.Game.Common;
using WriteOff.Game.Story;

namespace WriteOff.Game.Saves;

/// <summary>The whole game as a save holds it, taken from the bay and given back to a fresh one.</summary>
public static class GameSaves
{
    public static SavedGame Of(SaveDesk desk, DateTime now)
    {
        var bay = desk.Bay;
        var stores = bay.Stores;
        return new SavedGame
        {
            Version = SavedGame.CurrentVersion,
            SavedAt = now,
            Station = new SavedStation
            {
                Day = stores.Today,
                Tired = stores.Tired.Tiredness.State,
                SuitAirSeconds = stores.SuitAir.UsedSeconds,
                SecondsSinceDawn = bay.Power.SecondsSinceDawn,
            },
            Bay = BaySaves.Of(bay),
            Ring = RingSaves.Of(desk.Ring),
            Player = BodySaves.Of(bay.Player.Transform, bay.Player.Velocity, default),
            Read = [.. bay.Story.Log.Read.Select(fragment => fragment.Id)],
            WorldSeed = bay.Story.World.Seed,
            Board = bay.Board.Saved(),
        };
    }

    public static async Task Apply(SaveDesk desk, SavedGame game)
    {
        var bay = desk.Bay;
        var seed = game.WorldSeed ?? StoryShelf.FileSeed;
        if (bay.Story.World.Seed != seed)
        {
            StoryShelf.Reseed(bay, seed);
        }
        BayRestore.Apply(bay, game.Bay);
        bay.Stores.SuitAir.UsedSeconds = game.Station.SuitAirSeconds;
        bay.Power.SecondsSinceDawn = game.Station.SecondsSinceDawn;
        bay.Stores.Tired.Tiredness.State = game.Station.Tired;
        bay.Stores.Track(game.Station.Day);
        bay.Story.Log.Reads(game.Read);
        bay.Board = EvidenceBoard.From(game.Board);
        if (game.Ring is { } ring)
        {
            await RingSaves.Apply(desk.Ring, ring);
        }

        Teleport.Body(bay.Player, bay.GlobalTransform * BodySaves.Place(game.Player));
        bay.Player.Velocity = game.Player.Linear.ToGodot();
    }
}
