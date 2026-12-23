using WriteOff.Core.Sorting;
using WriteOff.Core.Tools;
using WriteOff.Game.Common;
using WriteOff.Game.Ship;
using PriceList = WriteOff.Core.Materials.PriceList;

namespace WriteOff.Game.Bay;

/// <summary>
/// What watches the drop points: the survey that reports what each holds, the feed that tells it which free pieces
/// are in the fields, the strip bench's work and the shredder's hopper.
/// </summary>
public sealed class DropWatch
{
    /// <summary>Builds the watch of <paramref name="rules"/>' drop points over the free pieces of the ship.</summary>
    /// <param name="rules">The drop points and their rules.</param>
    /// <param name="fields">The catch fields of the drop points, which say which pieces are in them.</param>
    /// <param name="tanks">The tanks the tank farm shows.</param>
    /// <param name="ship">The ship whose free pieces the drop points read.</param>
    public DropWatch(SortingRules rules, CatchFields fields, TankFarm tanks, ShipView ship)
    {
        var bench = new StripBench(rules);
        var stock = new ShredderStock();
        var keys = BayControls.Keys(ToolControls.UseTool);
        var stations = new Stations(tanks, bench) { UseKey = keys, Shredded = stock };
        this.Survey = new DropSurvey(rules, DataFiles.Load<PriceList>("prices.json"), stations);
        this.Feed = new SurveyFeed(this.Survey, fields, ship.Bodies.Free);
        this.Work = new BenchWork(bench, this.Survey, this.Feed);
        this.Hopper = new ShredderHopper(this.Survey, this.Feed, stock);
    }

    public DropSurvey Survey { get; }

    public SurveyFeed Feed { get; }

    /// <summary>The strip bench's work on the part laid on it.</summary>
    public BenchWork Work { get; }

    /// <summary>The shredder's hopper, which sorts its scrap into the bins on a night the shredder runs.</summary>
    public ShredderHopper Hopper { get; }
}
