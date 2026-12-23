using System;
using System.Linq;
using Godot;
using WriteOff.Game.Ship;

namespace WriteOff.Game.Smoke;

/// <summary>
/// The check that a log terminal's words sit on the screen of its model: inside the screen's bounds, a few millimetres
/// in front of its face, and wrapped no wider than the screen.
/// </summary>
public static class TerminalScreenCheck
{
    private const float Slack = 0.001f;
    private const float MostLift = 0.02f;

    /// <summary>Checks the labels under <paramref name="mesh"/>, the terminal's mesh, and returns how many.</summary>
    public static int Expect(MeshInstance3D mesh, string terminal)
    {
        var screen = ModelScreen.Of(mesh.Mesh)
            ?? throw new InvalidOperationException($"{terminal} has no face in the screen cell of its model");
        var labels = mesh.GetChildren().OfType<Label3D>().ToList();
        labels.ForEach(label => ExpectOn(label, screen, terminal));
        return labels.Count;
    }

    private static void ExpectOn(Label3D label, Aabb screen, string terminal)
    {
        var words = label.Transform * label.GetAabb();
        SmokeChecks.ExpectAbove(words.Size.Y, 0, $"the height of the words of {terminal}, once laid out");
        Within((words.Position.X, words.End.X), (screen.Position.X, screen.End.X), $"the words of {terminal} across");
        Within((words.Position.Y, words.End.Y), (screen.Position.Y, screen.End.Y), $"the words of {terminal} up");
        var depth = label.Position.Z;
        Within((depth, depth), (screen.Position.Z - MostLift, screen.Position.Z), $"the words of {terminal} in depth");
        var wrap = label.Width * label.PixelSize;
        SmokeChecks.ExpectBelow(wrap, screen.Size.X, $"how wide in metres the words of {terminal} wrap");
    }

    // Both ends of a span of the words lie inside the screen's span, to a millimetre.
    private static void Within((float Low, float High) words, (float Low, float High) screen, string what)
    {
        SmokeChecks.ExpectAbove(words.Low, screen.Low - Slack, $"the start of {what}");
        SmokeChecks.ExpectBelow(words.High, screen.High + Slack, $"the end of {what}");
    }
}
