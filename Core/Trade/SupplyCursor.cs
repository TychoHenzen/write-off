namespace WriteOff.Core.Trade;

/// <summary>Which option of which need the supply screen has marked, both counted from 0 in the screen's order.</summary>
public readonly record struct SupplyCursor(int Need, int Option)
{
    /// <summary>
    /// The cursor after <paramref name="step"/>. It goes round from the last need or option to the first, and a new
    /// need starts at its first option.
    /// </summary>
    public SupplyCursor Moved(CursorStep step, PriceBoard board)
    {
        var needs = board.Needs.Count;
        var options = board.OptionsOf(board.Needs[this.Need]).Count;
        return step switch
        {
            CursorStep.Up => new((this.Need + needs - 1) % needs, 0),
            CursorStep.Down => new((this.Need + 1) % needs, 0),
            CursorStep.Left => this with { Option = (this.Option + options - 1) % options },
            _ => this with { Option = (this.Option + 1) % options },
        };
    }

    /// <summary>The option the cursor marks on <paramref name="board"/>.</summary>
    public SupplyRate Chosen(PriceBoard board) => board.OptionsOf(board.Needs[this.Need])[this.Option];
}
