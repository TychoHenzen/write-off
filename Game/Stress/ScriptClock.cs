using Godot;

namespace WriteOff.Game.Stress;

/// <summary>
/// Notes when the physics frame's scripts are done. It runs after every other node, so with a node that runs first
/// and notes when they begin, it times the scripts.
/// </summary>
public partial class ScriptClock : Node
{
    /// <summary>When the last physics frame's scripts were done, in microseconds since the engine started.</summary>
    public ulong Done { get; private set; }

    public override void _Ready() => ProcessPhysicsPriority = int.MaxValue;

    public override void _PhysicsProcess(double delta) => Done = Time.GetTicksUsec();
}
