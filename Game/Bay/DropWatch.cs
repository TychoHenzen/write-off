using WriteOff.Core.Sorting;
using WriteOff.Core.Tools;
using WriteOff.Core.Trade;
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
    /// <param name="tanks">The tanks the tank farm shows.</param>
    /// <param name="ship">The ship whose free pieces the drop points read.</param>
    public DropWatch(SortingRules rules, TankFarm tanks, ShipView ship)
    {
        this.Fields = new CatchFields(rules.Catch);
        var bench = new StripBench(rules);
        var stock = new ShredderStock();
        var keys = BayControls.Keys(ToolControls.UseTool);
        var terms = DataFiles.Load<TradeTunables>("trade.json");
        var broker = terms.Broker;
        var read = BayControls.Keys(UiActions.ReadRecords);
        var stations = new Stations(tanks, bench)
        {
            UseKey = keys,
            ReadKey = read,
            Broker = broker,
            Hazmat = terms.Hazmat,
            Shredded = stock,
        };
        this.Survey = new DropSurvey(rules, DataFiles.Load<PriceList>("prices.json"), stations);
        this.Feed = new SurveyFeed(this.Survey, this.Fields, ship.Bodies.Free);
        this.Work = new BenchWork(bench, this.Survey, this.Feed);
        this.Hopper = new ShredderHopper(this.Survey, this.Feed, stock);
    }

    /// <summary>The fields that catch the pieces tipped into each drop point.</summary>
    public CatchFields Fields { get; }

    public DropSurvey Survey { get; }

    public SurveyFeed Feed { get; }

    /// <summary>The strip bench's work on the part laid on it.</summary>
    public BenchWork Work { get; }

    /// <summary>The shredder's hopper, which sorts its scrap into the bins on a night the shredder runs.</summary>
    public ShredderHopper Hopper { get; }
}
