using System.Linq;
using WriteOff.Core.Controls;
using WriteOff.Core.Eva;
using WriteOff.Core.Tools;
using WriteOff.Game.Common;
namespace WriteOff.Game.Bay;
/// <summary>Reads the controls file and binds every action in it, for the suit, the tools and the interface.</summary>
public static class BayControls
{
    private const string ControlsFile = "controls.json";

    /// <summary>The bindings the controls file gives, which the input map has taken.</summary>
    /// <exception cref="System.IO.InvalidDataException">The file leaves out an action the game asks about.</exception>
    public static ControlBindings Load()
    {
        var controls = DataFiles.Load<ControlBindings>(ControlsFile);
        controls.Require(EvaControls.Actions.Concat(ToolControls.Actions).Concat(UiActions.All), ControlsFile);
        InputBindings.Register(controls, ControlsFile);
        return controls;
    }

    /// <summary>The keys the controls file binds to <paramref name="action"/>, as the help shows them.</summary>
    public static string Keys(string action) =>
        InputBindings.Describe(
            DataFiles.Load<ControlBindings>(ControlsFile).Actions.First(binding => binding.Action == action));
}
