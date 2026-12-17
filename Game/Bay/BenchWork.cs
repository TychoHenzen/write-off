using System.Linq;
using Godot;
using WriteOff.Core.Sorting;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Bay;

/// <summary>
/// The strip bench at work in the bay. Each frame it works on the part that lies on the bench. When it strips a part,
/// the ship shows the change, the components it leaves move together into the bench's box, and the survey reads them
/// again.
/// </summary>
public sealed class BenchWork
{
    private readonly StripBench _bench;
    private readonly DropSurvey _survey;
    private readonly SurveyFeed _feed;

    public BenchWork(StripBench bench, DropSurvey survey, SurveyFeed feed)
    {
        _bench = bench;
        _survey = survey;
        _feed = feed;
    }

    /// <summary>
    /// Works <paramref name="seconds"/> on the part on the bench. The bench's box is in the local frame of
    /// <paramref name="frame"/>.
    /// </summary>
    public void Step(ShipView ship, Node3D frame, float seconds)
    {
        var stripped = _bench.Step(ship.Graph, _survey.OnBench(), seconds);
        if (stripped is null)
        {
            return;
        }

        ship.Apply(stripped);
        var left = stripped.Components.Select(part => (RigidBody3D)ship.Bodies.Of(part)).ToList();
        ComponentBodies.MoveInto(_bench, frame, left);
        _feed.Refresh(frame);
    }
}
