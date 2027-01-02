using System.Collections.Generic;
using WriteOff.Core.Story;

namespace WriteOff.Game.Story;

internal readonly record struct RingMapPointerContext(
    MapPlotProjection Projection,
    MapFrame? Frame,
    IReadOnlyList<MapMark> Marks);
