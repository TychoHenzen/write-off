using System.Linq;
using WriteOff.Core.Shuttle;
using WriteOff.Game.Bay;

namespace WriteOff.Game.Saves;

/// <summary>Refuses an unsafe save or load before any file or scene replacement is started.</summary>
internal static class SaveAvailability
{
    public static bool CanSave(SaveDesk desk)
    {
        if (desk.Hangar.State != ShuttleState.Parked)
        {
            desk.Hangar.Cockpit.Say("Leave the shuttle to save the game");
            return false;
        }

        if (!RingForSave(desk))
        {
            return false;
        }

        if (desk.Bay.GetChildren().OfType<WreckDraw>().Any())
        {
            desk.Say("Wait for the jaws to draw the wreck in, then save");
            return false;
        }

        return true;
    }

    public static bool CanLoad(SaveDesk desk)
    {
        if (!desk.Ring.IsBuilding)
        {
            return true;
        }

        desk.Say("Wait for the ring to finish loading, then save or load");
        return false;
    }

    private static bool RingForSave(SaveDesk desk)
    {
        if (desk.Ring.IsBuildFailed)
        {
            desk.Say("The ring failed to load; load another save instead");
            return false;
        }

        return CanLoad(desk);
    }
}
