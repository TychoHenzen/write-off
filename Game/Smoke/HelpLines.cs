using System.Collections.Generic;
using System.Linq;
using Godot;

namespace WriteOff.Game.Smoke;

/// <summary>
/// Where the controls help draws its lines, for the scripted checks that ask what the help reaches. The help is one
/// label with a line for each action, and it fills its box from the bottom up.
/// </summary>
public static class HelpLines
{
    /// <summary>The box of each line's text, in canvas coordinates and in the order of the help.</summary>
    public static IEnumerable<Rect2> Boxes(Label help)
    {
        var font = help.GetThemeFont("font");
        var size = help.GetThemeFontSize("font_size");
        var step = font.GetHeight(size) + help.GetThemeConstant("line_spacing");
        var lines = help.Text.Split('\n');
        var bottom = help.GetGlobalRect().End.Y;
        return lines.Select((line, index) => new Rect2(
            help.GlobalPosition.X,
            bottom - ((lines.Length - index) * step),
            font.GetStringSize(line, fontSize: size).X,
            step));
    }
}
