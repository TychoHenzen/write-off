using WriteOff.Core.Sorting;
using WriteOff.Core.Station;
using WriteOff.Core.Trade;

namespace WriteOff.Game.Bay;

/// <summary>Where the supply screen and the catalogue have their cursors, kept while the pages are away.</summary>
public sealed class DayCursors(Catalogue catalogue)
{
    /// <summary>The option the supply screen has marked.</summary>
    public SupplyCursor Supplies { get; private set; }

    /// <summary>The module the catalogue has marked, counted from 0 in its order.</summary>
    public int Module { get; private set; }

    /// <summary>The selected buyer for reactor cores in the hazmat locker.</summary>
    public HazmatBuyer Hazmat { get; private set; }

    /// <summary>
    /// Moves the cursor of <paramref name="page"/> by <paramref name="step"/> on <paramref name="board"/>'s options.
    /// It says whether the page has a cursor to move.
    /// </summary>
    public bool Move(DayPage page, CursorStep step, PriceBoard board)
    {
        if (page == DayPage.Catalogue)
        {
            Module = catalogue.Moved(Module, step);
            return true;
        }

        if (page == DayPage.Tender && step is CursorStep.Left or CursorStep.Right)
        {
            Hazmat = Hazmat == HazmatBuyer.Handler ? HazmatBuyer.Broker : HazmatBuyer.Handler;
            return true;
        }

        if (page != DayPage.Supplies)
        {
            return false;
        }

        Supplies = Supplies.Moved(step, board);
        return true;
    }
}
