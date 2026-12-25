namespace WriteOff.Core.Generation;

/// <summary>What sort of paper or message a <see cref="Document"/> is.</summary>
public enum DocumentKind
{
    /// <summary>The damage-control officer's record of an emergency and what was done about it.</summary>
    DamageControlLog,

    /// <summary>A message one crew member sent another.</summary>
    CrewMessage,

    /// <summary>A short note in the previous owner's own hand.</summary>
    Note,

    /// <summary>The ship's maintenance record: its age, its builder and the repairs on file.</summary>
    MaintenanceRecord,

    /// <summary>The ship's nav history: the places in the ring where it last fixed its position.</summary>
    NavHistory,

    /// <summary>A printed photo of the crew, kept where they lived.</summary>
    Photo,

    /// <summary>The list of what the ship carried, kept with the freight.</summary>
    Manifest,

    /// <summary>The ship's crew roster: the name of each crew member, in bunk order.</summary>
    CrewRoster,
}
