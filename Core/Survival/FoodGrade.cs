namespace WriteOff.Core.Survival;

/// <summary>The quality of food, which decides what a day of it does to morale.</summary>
public enum FoodGrade
{
    /// <summary>Standard packs, which leave morale as it was.</summary>
    Standard,

    /// <summary>Ration bricks, the cheapest food that keeps the player alive, which lower morale.</summary>
    RationBricks,

    /// <summary>Fresh food, the dearest, which raises morale.</summary>
    Fresh,
}
