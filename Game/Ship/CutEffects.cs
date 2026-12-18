using System.Linq;

namespace WriteOff.Game.Ship;

/// <summary>The fire and the air a live cut sets off on a ship, which belong to the ship and leave with it.</summary>
public static class CutEffects
{
    /// <summary>
    /// Takes every fire and every jet off <paramref name="ship"/> at once, with no fade. They are out of the tree before
    /// this returns, so the ship's children no longer list them, and their lights go dark at once.
    /// </summary>
    public static void Remove(ShipView ship)
    {
        var effects = ship.GetChildren().Where(child => child is CutFire or BlowoutJet).ToList();
        foreach (var effect in effects)
        {
            ship.RemoveChild(effect);
            effect.QueueFree();
        }
    }
}
