using Godot;

namespace WriteOff.Game.Ship;

/// <summary>The colour of a run's look, as a mesh carries it in its vertex colour for a shader to read.</summary>
internal static class LookColour
{
    // ASSUMPTION: a cable's or a pipe's look is a plain material with a colour, as every one in the bay scene is. On
    // any other look the colour is white. A vertex colour reaches the shader as it is, so it goes in linear.
    public static Color Of(Material surface) =>
        surface is BaseMaterial3D look ? look.AlbedoColor.SrgbToLinear() : Colors.White;
}
