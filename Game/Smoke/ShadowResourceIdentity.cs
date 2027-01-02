using Godot;
using WriteOff.Game.Bay;

namespace WriteOff.Game.Smoke;

/// <summary>Mutable sky resources belong to one bay, and only the immutable shader is shared.</summary>
internal readonly record struct ShadowResourceIdentity(
    ulong EnvironmentId, ulong SkyId, ulong MaterialId, string Shader)
{
    public static ShadowResourceIdentity Of(BreakingBay bay)
    {
        var environment = bay.GetNode<WorldEnvironment>("Environment").Environment;
        var sky = environment.Sky;
        var material = (ShaderMaterial)sky.SkyMaterial;
        return new(environment.GetInstanceId(), sky.GetInstanceId(), material.GetInstanceId(),
            material.Shader.ResourcePath);
    }

    public void ExpectIndependent(BreakingBay bay)
    {
        var fresh = Of(bay);
        SmokeChecks.ExpectEqual(fresh.EnvironmentId != EnvironmentId, true, "a fresh bay has its own environment");
        SmokeChecks.ExpectEqual(fresh.SkyId != SkyId, true, "a fresh bay has its own sky");
        SmokeChecks.ExpectEqual(fresh.MaterialId != MaterialId, true, "a fresh bay has its own sky shader material");
        SmokeChecks.ExpectEqual(fresh.Shader, Shader, "the fresh bay uses the same visual shader");
    }
}
