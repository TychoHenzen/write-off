using Godot;
using WriteOff.Core.Ships;

namespace WriteOff.Game.Ship;

/// <summary>
/// Switches the screen of a ship computer off while no power cell is plugged into it. A fitted model draws its screen
/// from a glowing palette cell of its skin, which shines whether or not it has power, so a dead computer wears a copy
/// of its skin with the glow off, and takes its own skin back once <see cref="PartCondition.Powered"/>.
/// </summary>
public static class DeadScreens
{
    private const string DeadName = "dead-screen";

    // The skin's dark screen cell catches a lamp's light as a pale patch like a halo. A fifth of the default specular
    // leaves a glassy sheen that reads as switched off.
    private const float FaintSheen = 0.1f;

    // The screen cell of the palette is a dark teal that reads as a lit screen under a lamp, so a dead one is
    // repainted a neutral black.
    private const int CellsAcross = 16;

    private static readonly Color Glass = new(0.03f, 0.035f, 0.04f);

    /// <summary>
    /// Gives the mesh of <paramref name="part"/> its dead look when the part is a computer without power, and its own
    /// skin otherwise. A mesh that wears something else, such as a crushed part's char, is left as it is.
    /// </summary>
    public static void Show(MeshInstance3D mesh, Part part)
    {
        if (Computers.IsTerminal(part) && !part.Powered)
        {
            Darken(mesh);
            return;
        }

        Restore(mesh);
    }

    /// <summary>
    /// Shows <paramref name="computer"/> as it stands now on <paramref name="ship"/>: its signs lit or dark, and its
    /// screen dead or not, after a power cell was plugged in or unplugged.
    /// </summary>
    public static void Relight(ShipView ship, PartId computer)
    {
        var mesh = PartNodes.MeshOf(ship.Bodies.Of(computer), computer);
        PartSigns.Relight(mesh, ship.Graph.Part(computer));
        Show(mesh, ship.Graph.Part(computer));
    }

    /// <summary>Whether <paramref name="mesh"/> wears the dead look.</summary>
    public static bool Shows(MeshInstance3D mesh) => mesh.MaterialOverride is { ResourceName: DeadName };

    private static void Restore(MeshInstance3D mesh)
    {
        if (Shows(mesh))
        {
            mesh.MaterialOverride = null;
        }
    }

    // ASSUMPTION: a part drawn as a model wears one glowing skin on every surface, so the first surface's skin
    // stands for the model. A part drawn as a plain box has no glow to put out.
    private static void Darken(MeshInstance3D mesh)
    {
        if (mesh.MaterialOverride is null
            && mesh.Mesh?.SurfaceGetMaterial(0) is StandardMaterial3D { EmissionEnabled: true } skin)
        {
            var dead = (StandardMaterial3D)skin.Duplicate();
            dead.EmissionEnabled = false;
            dead.MetallicSpecular = FaintSheen;
            dead.AlbedoTexture = Blanked(skin.AlbedoTexture);
            dead.ResourceName = DeadName;
            mesh.MaterialOverride = dead;
        }
    }

    // A copy of the palette with the screen's cell painted over, or the palette itself when it cannot be read.
    private static Texture2D? Blanked(Texture2D? palette)
    {
        if (palette?.GetImage() is not { } image)
        {
            return palette;
        }

        if (image.IsCompressed())
        {
            image.Decompress();
        }

        var cell = image.GetWidth() / CellsAcross;
        var left = (int)(ModelScreen.Cell * CellsAcross - 0.5f) * cell;
        image.FillRect(new Rect2I(left, 0, cell, image.GetHeight()), Glass);
        return ImageTexture.CreateFromImage(image);
    }
}
