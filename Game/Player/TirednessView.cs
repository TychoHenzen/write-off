using Godot;

namespace WriteOff.Game.Player;

/// <summary>
/// What a tired player sees: a veil over the 3D view that softens it and darkens its edge with a slow breath, and
/// shuts it almost to black when the player dozes off. It sits under the HUD, so the readouts stay sharp.
/// </summary>
public partial class TirednessView : CanvasLayer
{
    /// <summary>The full-screen rectangle whose shader draws the veil.</summary>
    [Export]
    public ColorRect Veil { get; set; } = null!;

    private ShaderMaterial Shader => (ShaderMaterial)Veil.Material;

    /// <summary>How far the view has softened, from 0 to 1.</summary>
    public float Haze => (float)Shader.GetShaderParameter("haze");

    /// <summary>How far the eyes have shut, from 0 to 1.</summary>
    public float Darkness => (float)Shader.GetShaderParameter("darkness");

    /// <summary>Sets how long one slow breath takes, in seconds.</summary>
    public void Breathe(float seconds) => Shader.SetShaderParameter("breath_seconds", seconds);

    /// <summary>Draws the view as soft as <paramref name="haze"/> and as shut as <paramref name="darkness"/>.</summary>
    public void Soften(float haze, float darkness)
    {
        Veil.Visible = haze > 0 || darkness > 0;
        Shader.SetShaderParameter("haze", haze);
        Shader.SetShaderParameter("darkness", darkness);
    }
}
