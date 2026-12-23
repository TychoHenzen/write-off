using System.Collections.Generic;
using Godot;

namespace WriteOff.Game.Smoke;

/// <summary>Keeps what Godot prints, so a scripted check can read the lines of a script that only prints.</summary>
public partial class PrintedLines : Logger
{
    public List<string> Lines { get; } = [];

    public override void _LogMessage(string message, bool error) => Lines.Add(message);
}
