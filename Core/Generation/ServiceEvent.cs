namespace WriteOff.Core.Generation;

/// <summary>One thing that happened to a ship during its service life, and the module it happened in.</summary>
public sealed record ServiceEvent(ServiceEventKind Kind, ModuleKind Module);
