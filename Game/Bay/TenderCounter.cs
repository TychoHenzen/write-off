using System.Collections.Generic;
using Godot;
using WriteOff.Core.Sorting;
using WriteOff.Core.Trade;
using WriteOff.Game.Common;

namespace WriteOff.Game.Bay;

/// <summary>
/// The keys of the Tender's call: opening its counter or its supply screen, moving over the screen's options and
/// striking a deal.
/// </summary>
public sealed class TenderCounter(TenderDesk tender, DayDesk desk, System.Action<string> say)
{
    private static readonly (StringName Action, CursorStep Step)[] Steps =
    [
        (UiActions.SupplyUp, CursorStep.Up),
        (UiActions.SupplyDown, CursorStep.Down),
        (UiActions.SupplyLeft, CursorStep.Left),
        (UiActions.SupplyRight, CursorStep.Right),
    ];

    /// <summary>Puts what each of the Tender's keys does into <paramref name="keys"/>.</summary>
    public void Bind(IDictionary<StringName, System.Action> keys)
    {
        keys[UiActions.OpenTender] = () => this.Open(DayPage.Tender);
        keys[UiActions.OpenSupplies] = () => this.Open(DayPage.Supplies);
        keys[UiActions.TenderSell] = this.Sell;
        keys[UiActions.OpenCatalogue] = () => this.Open(DayPage.Catalogue);
        keys[UiActions.BuySupply] = this.Buy;
        foreach (var (action, step) in Steps)
        {
            keys[action] = () => this.Move(action, step);
        }
    }

    // A day the Tender does not call says so, and gives the next call, instead of opening an empty counter.
    private void Open(DayPage page)
    {
        if (desk.Page != page && !tender.Calls)
        {
            say(tender.Away());
            return;
        }

            desk.Toggle(page, tender.HazmatBuyer);
    }

    // A deal is struck only across the open page, and the page is written again from what the deal left.
    private void Sell()
    {
        if (desk.Page != DayPage.Tender)
        {
            return;
        }

        say(tender.Sell());
        desk.Show(DayPage.Tender, tender.HazmatBuyer);
    }

    private void Buy()
    {
        if (desk.Page == DayPage.Supplies)
        {
            desk.Report(tender.Buy(desk.Cursors.Supplies));
        }

        if (desk.Page == DayPage.Catalogue)
        {
            desk.Report(tender.Build(desk.Cursors.Module));
        }
    }

    private void Move(StringName action, CursorStep step)
    {
        if (desk.Page == DayPage.Tender && tender.HasHazmatCores)
        {
            tender.ChooseHazmatBuyer(action == UiActions.SupplyRight
                ? HazmatBuyer.Broker
                : HazmatBuyer.LicensedHandler);
            desk.Show(DayPage.Tender, tender.HazmatBuyer);
            return;
        }

        desk.Move(step);
    }
}
