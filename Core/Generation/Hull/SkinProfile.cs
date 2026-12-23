using System.Numerics;

namespace WriteOff.Core.Generation.Hull;

/// <summary>The shape of the hull's section that a maker builds round a module's plating.</summary>
internal abstract class SkinProfile
{
    protected SkinProfile(SkinTunables skin) => Skin = skin;

    protected SkinTunables Skin { get; }

    /// <summary>The ring of the section round <paramref name="face"/>, at <paramref name="z"/>.</summary>
    public Station Section(Cross face, float z) => new(z, face.Centre, Containing.Scale(this.Outline(face), face));

    /// <summary>The corners of the outline, counter-clockwise from the bow, before it grows to hold the face.</summary>
    protected abstract IReadOnlyList<Vector2> Outline(Cross face);
}
