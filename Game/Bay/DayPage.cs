namespace WriteOff.Game.Bay;

/// <summary>The pages of the day that can be up over the screen.</summary>
public enum DayPage
{
    /// <summary>No page: the player is at work in the bay.</summary>
    None,

    /// <summary>The night screen, with the days of runway.</summary>
    Night,

    /// <summary>The dawn's price board.</summary>
    Dawn,

    /// <summary>The Tender's call.</summary>
    Tender,

    /// <summary>The Tender's supply screen.</summary>
    Supplies,

    /// <summary>The Tender's catalogue of modules.</summary>
    Catalogue,

    /// <summary>The current buyers and their prices.</summary>
    Prices,

    /// <summary>The finds pinned to the evidence board.</summary>
    Finds,
}
