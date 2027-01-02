using System.IO;
using System.Threading.Tasks;
using Godot;

namespace WriteOff.Game.Smoke;

/// <summary>Optional actual viewport evidence of the interaction smoke at its requested window size.</summary>
internal static class StationSmokeEvidence
{
    private static string Folder => OS.GetEnvironment("WRITEOFF_SMOKE_EVIDENCE");

    public static void SizeWindow(SceneTree tree)
    {
        if (Folder.Length == 0)
        {
            SmokeGui.SizeWindow(tree);
        }
    }

    public static async Task Capture(SceneTree tree, string name)
    {
        if (Folder.Length == 0)
        {
            return;
        }

        await SmokeChecks.PhysicsFrames(tree, 3);
        using var image = tree.Root.GetTexture().GetImage();
        SmokeChecks.ExpectEqual(image.GetSize(), tree.Root.Size, "the rendered evidence resolution");
        SmokeChecks.ExpectEqual(image.SavePng(Path.Combine(Folder, name + ".png")), Error.Ok, "saving evidence");
        GD.Print($"STATION EVIDENCE: {name} {image.GetWidth()}x{image.GetHeight()}");
    }
}
