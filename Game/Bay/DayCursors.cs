using System.Linq;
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

    /// <summary>Whether the Tender sale sends reactor cores to the broker.</summary>
    public HazmatBuyer SelectedHazmatBuyer { get; private set; }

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

        if (page != DayPage.Supplies)
        {
            return false;
        }

        Supplies = Supplies.Moved(step, board);
        return true;
    }

    /// <summary>Moves the selected hazmat buyer when <paramref name="stock"/> has reactor cores to sell.</summary>
    public bool MoveHazmatBuyer(DayPage page, CursorStep step, Stockroom stock)
    {
        if (page != DayPage.Tender || step is not (CursorStep.Left or CursorStep.Right) ||
            !stock.Lots.Any(lot => lot.Channel == HazmatTerms.Channel))
        {
            return false;
        }

        SelectedHazmatBuyer = SelectedHazmatBuyer == HazmatBuyer.Broker
            ? HazmatBuyer.LicensedHandler
            : HazmatBuyer.Broker;
        return true;
    }
}
