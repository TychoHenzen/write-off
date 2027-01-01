using System.Collections.Generic;
using WriteOff.Core.Field;
using WriteOff.Core.Scanning;
using WriteOff.Core.Ships;
using WriteOff.Core.Shuttle;

namespace WriteOff.Game.Ring;

/// <summary>The pure managed result of generating a wreck, before any Godot resources or scene nodes are created.</summary>
internal sealed record WreckPlan(Wreck Wreck, WreckDamage Damage, FieldStrip? Strip, IReadOnlyList<Part> Parts);
