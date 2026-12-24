using System.Collections.Generic;
using System.Linq;
using Godot;
using WriteOff.Core.Geometry;

namespace WriteOff.Game.Common;

/// <summary>A model as loaded: its mesh, and its skin, or null to wear the material of what it stands for.</summary>
public sealed record ModelLook(Mesh Mesh, Material? Skin)
{
    /// <summary>Whether its front, along its own +Z axis, turns to face into the room.</summary>
    public bool FacesRoom { get; init; }

    /// <summary>Whether its front, along its own +Z axis, turns to face the ship's bow.</summary>
    public bool FacesFore { get; init; }

    /// <summary>Whether it stretches to fill its part's whole box, as a frame's model does.</summary>
    public bool FillsBox { get; init; }

    /// <summary>Whether its part's marks are drawn over it. A model with a look of its own turns this off.</summary>
    public bool BearsMarks { get; init; } = true;

    /// <summary>Models of the same thing at other proportions, such as a taller crate.</summary>
    public IReadOnlyList<ModelLook> Alternates { get; init; } = [];

    /// <summary>
    /// The model of this one and its alternates that fits <paramref name="part"/> best, which is this one when it has
    /// no alternates.
    /// </summary>
    public ModelLook For(Box part)
    {
        if (Alternates.Count == 0)
        {
            return this;
        }

        var models = new[] { this }.Concat(Alternates).ToList();
        return models[ModelChoice.Best([.. models.Select(model => model.Mesh.GetAabb().ToNumerics())], part)];
    }
}
