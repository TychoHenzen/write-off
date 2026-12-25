using System;
using System.Collections.Generic;
using Godot;
using WriteOff.Core.Story;

namespace WriteOff.Game.Bay;

/// <summary>The strings the player drew, each a thin box from one pin head to another.</summary>
public static class BoardStrings
{
    private const float Thickness = 0.025f;
    private const float StringLift = 0.09f;

    public static void AddTo(BoardHang hang, IReadOnlyList<PinString> strings)
    {
        foreach (var drawn in strings)
        {
            var from = HeadOf(hang, drawn.From);
            var to = HeadOf(hang, drawn.To);
            var length = from.DistanceTo(to);
            var line = BoardBox.Of(new Vector3(length, Thickness, Thickness), (from + to) / 2, hang.Look.Cord);
            line.Rotation = new Vector3(0, 0, MathF.Atan2(to.Y - from.Y, to.X - from.X));
            hang.Root.AddChild(line);
        }
    }

    private static Vector3 HeadOf(BoardHang hang, PinId pin)
    {
        var head = hang.Point(hang.Spread.CardOf(pin), StringLift);
        return head + new Vector3(0, BoardCards.HeadAt(hang.Tunables).Y, 0);
    }
}
