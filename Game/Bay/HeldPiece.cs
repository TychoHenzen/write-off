using Godot;

namespace WriteOff.Game.Bay;

/// <summary>
/// The piece on the grapple, which the drop points' fields neither pull nor damp. Without the fields' damping a heavy
/// piece leaves a field as fast as the grapple moves it anywhere else. A piece the grapple lets go of is damped again.
/// </summary>
public sealed class HeldPiece
{
    private RigidBody3D? _body;

    /// <summary>
    /// Takes <paramref name="held"/>, the body on the grapple or null, out of the fields' damping, puts the body it
    /// held before back in, and returns <paramref name="held"/>.
    /// </summary>
    public RigidBody3D? Follow(RigidBody3D? held)
    {
        if (held != _body)
        {
            Damp(_body, RigidBody3D.DampMode.Combine);

            // ASSUMPTION: part bodies have no damping of their own, as the bay sets none, so Replace leaves the held
            // piece undamped. A part given damping of its own would slow on the grapple in a field again.
            Damp(held, RigidBody3D.DampMode.Replace);
            _body = held;
        }

        return held;
    }

    // Replace puts the body's own damping, which is none, in place of a field's; Combine, Godot's default, adds the
    // field's back. The strip bench may have freed the body the grapple held.
    private static void Damp(RigidBody3D? body, RigidBody3D.DampMode mode)
    {
        if (body is null || !GodotObject.IsInstanceValid(body))
        {
            return;
        }

        body.LinearDampMode = mode;
        body.AngularDampMode = mode;
    }
}
