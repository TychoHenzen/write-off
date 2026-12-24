using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Story;
using WriteOff.Game.Common;

namespace WriteOff.Game.Bay;

/// <summary>
/// Pins what the player finds. Each tick it reads the part the crosshair rests on within the tool's reach, so a
/// player who looks at a log terminal's screen, a photo or a manifest up close has found it, and nothing else pins an
/// item: selling or scrapping it does not.
/// </summary>
public partial class EvidenceWatch : Node
{
    private BoardTunables _tunables = null!;

    [Export]
    public BreakingBay Bay { get; set; } = null!;

    public override void _Ready() => _tunables = DataFiles.Load<BoardTunables>("board.json");

    public override void _PhysicsProcess(double delta)
    {
        var docked = Bay.Berth.Fitting.Docked;
        var part = Bay.Player.Tools.Hand?.Aimed?.Part;
        IReadOnlyList<string> shown = part is null ? [] : ShownEvidence.On(part);
        if (docked is null || shown.Count == 0)
        {
            return;
        }

        var added = Bay.Board.Find(PinShip.Of(docked.Named), shown);
        if (added.Count > 0)
        {
            var kinds = string.Join(", ", added.Select(pin => pin.Words.Split('\n')[0].ToLowerInvariant()));
            Bay.Hud.ShowRescue($"Pinned to the board: {kinds}", _tunables.NoticeSeconds);
        }
    }
}
