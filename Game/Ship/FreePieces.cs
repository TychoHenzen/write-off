using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;
using WriteOff.Game.Common;

namespace WriteOff.Game.Ship;

/// <summary>
/// The rigid bodies of the free pieces: the piece each one carries as of the last ship change, and which of them are
/// awake. A body reports when the physics engine puts it to sleep or wakes it, but not a change made from code, so
/// code wakes and stops a piece through <see cref="Wake"/> and <see cref="Stop"/>.
/// </summary>
public sealed class FreePieces
{
    private readonly Dictionary<RigidBody3D, Piece> _pieces = [];
    private readonly HashSet<RigidBody3D> _awake = [];

    /// <summary>The rigid body of each free piece.</summary>
    public IReadOnlyCollection<RigidBody3D> All => _pieces.Keys;

    /// <summary>The rigid body of each free piece that is awake.</summary>
    public IReadOnlySet<RigidBody3D> Awake => _awake;

    /// <summary>Notes that <paramref name="body"/> carries <paramref name="piece"/> from now on.</summary>
    public void Carry(RigidBody3D body, Piece piece)
    {
        if (_pieces.TryAdd(body, piece))
        {
            body.SleepingStateChanged += () => Follow(body);
            Follow(body);
            return;
        }

        _pieces[body] = piece;
    }

    /// <summary>Forgets <paramref name="body"/>, which carries no piece any more.</summary>
    public void Forget(RigidBody3D body)
    {
        _pieces.Remove(body);
        _awake.Remove(body);
    }

    /// <summary>Wakes <paramref name="body"/>, so it takes forces again.</summary>
    public void Wake(RigidBody3D body)
    {
        body.Sleeping = false;
        Follow(body);
    }

    /// <summary>Puts <paramref name="body"/> to sleep where it is.</summary>
    public void Stop(RigidBody3D body)
    {
        // Jolt stops a body it puts to sleep, but the node would go on reporting the old velocity, which a cut would
        // carry to the halves.
        body.LinearVelocity = Vector3.Zero;
        body.AngularVelocity = Vector3.Zero;
        body.Sleeping = true;
        Follow(body);
    }

    /// <summary>
    /// The free pieces among <paramref name="bodies"/>, each with its centre of mass in the local frame of
    /// <paramref name="frame"/>. A body that carries no piece, such as one the strip bench just took away, is left out.
    /// </summary>
    public IReadOnlyList<LoosePiece> Loose(IEnumerable<RigidBody3D> bodies, Node3D frame) =>
        bodies.Where(_pieces.ContainsKey)
            .Select(body => new LoosePiece(_pieces[body], PieceBodies.CenterIn(frame, body).ToNumerics()))
            .ToList();

    // A body that left the ship's pieces may still report once on its way out of the scene; it stays forgotten.
    private void Follow(RigidBody3D body)
    {
        _awake.Remove(body);
        if (_pieces.ContainsKey(body) && !body.Sleeping)
        {
            _awake.Add(body);
        }
    }
}
