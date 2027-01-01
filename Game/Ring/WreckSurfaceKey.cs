using Godot;

namespace WriteOff.Game.Ring;

internal readonly record struct WreckSurfaceKey(
    Material? Material, Material? Overlay, Mesh.ArrayFormat Format, uint Layers,
    GeometryInstance3D.ShadowCastingSetting Shadow);
