namespace WriteOff.Core.Survival;

/// <summary>Whether the player holds the use key.</summary>
public enum UseKeyState
{
    /// <summary>The player has let go of the key.</summary>
    Released,

    /// <summary>The player holds the key down.</summary>
    Held,

    /// <summary>The interface has taken control and cancels work even during a doze.</summary>
    Interrupted,
}
