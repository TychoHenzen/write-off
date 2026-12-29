using System;
using System.Linq;
using Godot;
using WriteOff.Core.Generation;
using WriteOff.Game.Preview;

namespace WriteOff.Game.Smoke;

/// <summary>Checks that role cards draw fitted equipment, not the similar exterior.</summary>
public static class BatchEquipment
{
    public static void Expect(BatchCard card, ShipRole? filter)
    {
        var prefix = filter switch
        {
            ShipRole.MiningTug => "rig",
            ShipRole.Patrol => "armoury",
            ShipRole.SurveyShip => "lab",
            _ => null,
        };
        if (prefix is null)
        {
            return;
        }

        var equipment = card.Picture.GetChildren().OfType<MeshInstance3D>().ToList();
        var onlyModule = equipment.All(mesh => mesh.Name.ToString().StartsWith(prefix, StringComparison.Ordinal));
        SmokeChecks.ExpectEqual(onlyModule,
            true, $"whether each {filter} preview isolates the working module");
        SmokeChecks.ExpectEqual(equipment.Any(HasEquipmentGeometry), true,
            $"whether the {filter} equipment is modelled");
    }

    private static bool HasEquipmentGeometry(MeshInstance3D part) =>
        part.Mesh is ArrayMesh mesh && mesh.GetSurfaceCount() > 0 && mesh.SurfaceGetArrayLen(0) > 24;
}
