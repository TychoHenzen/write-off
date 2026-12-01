namespace WriteOff.Core.Physics;

/// <summary>How strongly an awake free piece claims to stay awake.</summary>
/// <param name="Distance">How far its centre of mass is from the player, in metres. Nearer is stronger.</param>
/// <param name="InUse">Whether the grapple holds it or a drop point draws it in. That outranks any distance.</param>
public readonly record struct BodyClaim(float Distance, bool InUse);
