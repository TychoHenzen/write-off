using WriteOff.Core.Survival;
using WriteOff.Game.Hud;

namespace WriteOff.Game.Bay;

public sealed class StationMedicalTreatment(HudLayer hud, StationHealth health, double noticeSeconds)
{
    public void Use(StationDay today)
    {
        if (today.Stored.MedicalTreatments < 1)
        {
            hud.ShowRescue("No medical treatments available", noticeSeconds);
            return;
        }

        health.Treat();
    }
}
