namespace WriteOff.Core.Scanning;

/// <summary>
/// The wreck a scan reads, by its place in the list of wrecks, or none, with what the cockpit says when there is none.
/// </summary>
public sealed record ScanAim(int? Wreck, string Notice);
