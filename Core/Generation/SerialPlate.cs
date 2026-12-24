namespace WriteOff.Core.Generation;

/// <summary>The serial a hauler's hull plate carries, and what the relay's public registry says of it.</summary>
/// <param name="Serial">The serial as the plate shows it, such as <c>HY-0007</c>.</param>
/// <param name="Entry">The registry's entry for the serial, starting with the serial itself.</param>
public sealed record SerialPlate(string Serial, string Entry);
