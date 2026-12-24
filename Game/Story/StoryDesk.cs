using System.Collections.Generic;
using Godot;
using WriteOff.Core.Ring;
using WriteOff.Core.Story;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;

namespace WriteOff.Game.Story;

/// <summary>
/// The player's side of the story: it notes each fragment the crosshair rests on, tells the player when the words name
/// a place, and opens the ring map that shows those places.
/// </summary>
public partial class StoryDesk : Node
{
    private BreakingBay _bay = null!;
    private StoryWorld _world = null!;
    private RingLayout _ring = null!;

    /// <summary>The fragments the player has read.</summary>
    public StoryLog Log { get; private set; } = null!;

    /// <summary>The ring map, shown while the player has it open.</summary>
    public RingMapScreen Map { get; } = new();

    /// <summary>The desk for <paramref name="world"/>, added to <paramref name="bay"/>, its map on screen.</summary>
    public static StoryDesk Open(BreakingBay bay, StoryWorld world)
    {
        var desk = new StoryDesk
        {
            _bay = bay,
            _world = world,
            _ring = DataFiles.Load<RingLayout>("ring.json"),
            Log = new StoryLog(world.Story),
        };
        bay.AddChild(desk);
        bay.Hud.AddChild(desk.Map);
        if (OS.IsDebugBuild())
        {
            DevKey.AddTo(desk, "dev_read_pods_away", () => desk.Read(["pods-away"]));
            DevKey.AddTo(desk, "dev_read_beacon_ledger", () => desk.Read(["beacon-ledger"]));
        }

        return desk;
    }

    // ASSUMPTION: a player reads a screen or paper by resting the crosshair on it within the tool's reach, because
    // nothing yet says how a player reads one, and the tool panel already reads what the crosshair rests on.
    public override void _PhysicsProcess(double delta)
    {
        var tools = _bay.Player.Tools;
        Read(tools.HasTools ? tools.Hand.Aimed?.Part.Papers : null);
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (!@event.IsActionPressed(UiActions.RingMap))
        {
            return;
        }

        if (Map.Visible)
        {
            Map.Hide();
            return;
        }

        Map.Open(RingMap.Of(_ring, _world, Log));
    }

    private void Read(IReadOnlyList<string>? papers)
    {
        if (papers is not { Count: > 0 })
        {
            return;
        }

        var read = Log.Reads(papers);
        if (read.Count > 0)
        {
            _bay.Hud.ShowRescue(StoryNotice.Of(_world.Story, read), _world.Story.NoticeSeconds);
        }
    }
}
