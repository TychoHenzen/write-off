using System.Threading.Tasks;
using Godot;
using WriteOff.Core.Survival;
using WriteOff.Game.Bay;

namespace WriteOff.Game.Smoke;

/// <summary>
/// A scripted check of the debug inputs of <see cref="WellbeingDevKeys"/>, which a capture of #220 uses to put two
/// players at the same second awake with different supplies and morale. Each pair of the examples is pressed in one
/// run, and the level of the tiredness is read at once: a player who is mildly tired is in the announcement of a
/// wave, and one who is rested is not.
/// </summary>
public partial class WellbeingSmoke : Node
{
    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override async void _Ready()
    {
        await SmokeChecks.PhysicsFrames(GetTree(), 2);
        await Check("E1 without food", TirednessLevel.Mild, "dev_morale_0", "dev_food_gone", "dev_awake_1200");
        await Check("E1 with food", TirednessLevel.Rested, "dev_stores_back", "dev_awake_1200");
        await Check("E2 without water", TirednessLevel.Mild, "dev_water_gone", "dev_awake_900");
        await Check("E2 without food", TirednessLevel.Rested, "dev_stores_back", "dev_food_gone", "dev_awake_900");
        await Check("E3 with nothing", TirednessLevel.Mild, "dev_stores_gone", "dev_awake_720");
        await Check("E3 without water", TirednessLevel.Rested, "dev_stores_back", "dev_water_gone", "dev_awake_720");
        await Check("E4 at morale 5", TirednessLevel.Rested, "dev_stores_back", "dev_morale_5", "dev_awake_1900");
        await Check("E4 at morale 0", TirednessLevel.Mild, "dev_morale_0", "dev_awake_1900");
        await Check("E5 at morale -5", TirednessLevel.Mild, "dev_morale_minus_5", "dev_awake_1500");
        await Check("E5 at morale 0", TirednessLevel.Rested, "dev_morale_0", "dev_awake_1500");
        await Check("E6 at 2300 s", TirednessLevel.Rested, "dev_morale_20", "dev_awake_2300");
        await Check("E6 at 2400 s", TirednessLevel.Mild, "dev_awake_2400");
        await Check("rested again", TirednessLevel.Rested, "dev_player_rested");
        SmokeChecks.Pass(this);
    }

    private async Task Check(string name, TirednessLevel level, params string[] actions)
    {
        foreach (var action in actions)
        {
            await SmokeChecks.Tap(GetTree(), action);
        }

        var tiredness = Bay.Stores.Tired.Tiredness;
        SmokeChecks.ExpectEqual(tiredness.Level, level, $"the tiredness of {name}");
        var announced = tiredness.Phase == TirednessPhase.Announced;
        SmokeChecks.ExpectEqual(announced, level != TirednessLevel.Rested, $"whether {name} is in an announcement");
    }
}
