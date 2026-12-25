namespace WriteOff.Core.Survival;

/// <summary>
/// How fast a player tires and when each level starts, given their <paramref name="wellbeing"/>: an empty food or water
/// store tires them faster, and morale moves the start of every level.
/// </summary>
internal readonly struct TirednessPace(TirednessTunables tunables, Wellbeing wellbeing)
{
    private double Shift => wellbeing.LevelShift(tunables.Wellbeing);

    /// <summary>How many seconds awake the player needs before mild tiredness starts.</summary>
    public double MildAfterSeconds => tunables.MildAfterSeconds + Shift;

    /// <summary>How many seconds of tiredness a second awake adds while no tool is in use.</summary>
    public double Rate => 1 + wellbeing.ExtraRate(tunables.Wellbeing);

    /// <summary>How many seconds of tiredness a second awake adds while a tool is in use, which is hard work.</summary>
    public double HardWorkRate => Rate + tunables.HardWorkExtra;

    /// <summary>The level of a player who has <paramref name="tiredSeconds"/> of tiredness.</summary>
    public TirednessLevel LevelOf(double tiredSeconds) =>
        tiredSeconds >= tunables.SevereAfterSeconds + Shift ? TirednessLevel.Severe
        : tiredSeconds >= tunables.HeavyAfterSeconds + Shift ? TirednessLevel.Heavy
        : tiredSeconds >= MildAfterSeconds ? TirednessLevel.Mild
        : TirednessLevel.Rested;
}
