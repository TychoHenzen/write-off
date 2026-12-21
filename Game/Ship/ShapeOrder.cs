using Godot;

namespace WriteOff.Game.Ship;

/// <summary>
/// Notes which bodies had shapes moved to or from them in this physics frame. The engine names a shape in a contact by
/// its place in the body's list, and moving a shape to another body shifts every place after it, so a contact read
/// after a cut in the same frame names the wrong shape, or one the body no longer has.
/// </summary>
public static class ShapeOrder
{
    private const string Key = "shapes_moved_in_frame";

    /// <summary>Notes that shapes moved to or from <paramref name="body"/> in this physics frame.</summary>
    public static void Moved(Node body) => body.SetMeta(Key, Engine.GetPhysicsFrames());

    /// <summary>Whether the engine's contacts of <paramref name="body"/> name its shapes by an order it lost.</summary>
    public static bool Shifted(Node body) =>
        body.HasMeta(Key) && body.GetMeta(Key).AsUInt64() == Engine.GetPhysicsFrames();
}
