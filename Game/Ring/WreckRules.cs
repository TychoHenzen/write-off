using System.Collections.Generic;
using WriteOff.Core.Generation;
using WriteOff.Core.Scanning;
using WriteOff.Core.Shuttle;

namespace WriteOff.Game.Ring;

/// <summary>The rules a wreck in the ring is built by: its generator, its hazards and what towing does to it.</summary>
public sealed record WreckRules(GeneratorTunables Generator, IReadOnlyList<HazardTunables> Hazards, TowTunables Tow);
