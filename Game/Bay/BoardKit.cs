using WriteOff.Core.Story;

namespace WriteOff.Game.Bay;

/// <summary>What the corkboard is drawn from: its tunables, its materials and the rock outcrop it hangs on.</summary>
public sealed record BoardKit(BoardTunables Tunables, BoardLook Look, BoardWall Wall);
