using System.Collections.Generic;
using Godot;
using WriteOff.Core.Ring;
using WriteOff.Core.Ships;
using WriteOff.Core.Story;
using WriteOff.Game.Bay;
using WriteOff.Game.Common;

namespace WriteOff.Game.Story;

/// <summary>
/// The player's side of the story: it notes each fragment the crosshair rests on, tells the player when the words name
/// a place, opens the ring map that shows those places, and has the shuttle's readout name a marked place it flies by.
/// </summary>
public partial class StoryDesk : Node
{
    // Above the HUD, the day's pages and the shuttle's readouts, so the map covers the help text.
    private const int MapLayer = 3;
    private BreakingBay _bay = null!;
    private RingLayout _ring = null!;
    private ShuttleTrack _shuttle = null!;

    /// <summary>The story of the world this game was built from.</summary>
    public StoryWorld World { get; private set; } = null!;

    /// <summary>The fragments the player has read.</summary>
    public StoryLog Log { get; private set; } = null!;

    /// <summary>The ring map, shown while the player has it open.</summary>
    public RingMapScreen Map { get; } = new();

    /// <summary>The desk for <paramref name="world"/>, added to <paramref name="bay"/>, its map on screen.</summary>
    public static StoryDesk Open(BreakingBay bay, StoryWorld world)
    {
        var desk = new StoryDesk { _bay = bay, _ring = DataFiles.Load<RingLayout>("ring.json") };
        desk.Reset(world);
        bay.AddChild(desk);
        var layer = new CanvasLayer { Layer = MapLayer };
        desk.Map.Help = bay.Hud.Help;
        layer.AddChild(desk.Map);
        bay.AddChild(layer);
        desk._shuttle = new ShuttleTrack(bay);
        if (OS.IsDebugBuild())
        {
            StoryDevKeys.AddTo(desk, bay);
        }

        return desk;
    }

    /// <summary>Starts the story over in <paramref name="world"/>: nothing is read, no place is marked.</summary>
    public void Reset(StoryWorld world) => (World, Log) = (world, new StoryLog(world.Story));

    /// <summary>Notes that the player read <paramref name="papers"/>, and tells them what the words name.</summary>
    public void Read(IReadOnlyList<string>? papers)
    {
        if (papers is not { Count: > 0 })
        {
            return;
        }

        var read = Log.Reads(papers);
        if (read.Count > 0)
        {
            _bay.Hud.ShowRescue(StoryNotice.Of(World.Story, read), World.Story.NoticeSeconds);
        }
    }

    // ASSUMPTION: a player reads a screen or paper by resting the crosshair on it within the tool's reach, because
    // nothing yet says how a player reads one, and the tool panel already reads what the crosshair rests on.
    public override void _PhysicsProcess(double delta)
    {
        var tools = _bay.Player.Tools;
        Read(tools.HasTools && tools.Hand.Aimed is { } aimed ? Computers.PapersShown(aimed.Part) : null);
        // ASSUMPTION: a wreck lies where the story file put it, since the anchor wrecks only turn in place.
        var near = _shuttle.Flying ? Log.PlaceNear(_shuttle.InRing, World.Story.NearMetres) : null;
        _shuttle.Name(near?.Name);
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (Map.Visible && @event.IsActionPressed(UiActions.ReleaseMouse))
        {
            Map.Close();
            GetViewport().SetInputAsHandled();
            return;
        }

        if (!@event.IsActionPressed(UiActions.RingMap))
        {
            return;
        }

        if (Map.Visible)
        {
            Map.Close();
            GetViewport().SetInputAsHandled();
            return;
        }

        var marks = RingMap.Of(_ring, RingMap.Scattered(World, _shuttle.Adrift(_ring, World)), Log);
        Map.Open(RingMap.Band(_ring), _shuttle.Flying ? [.. marks, RingMap.ShuttleAt(_shuttle.InRing)] : marks);
        GetViewport().SetInputAsHandled();
    }
}
