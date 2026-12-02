using System.Collections.Generic;
using System.Linq;
using WriteOff.Core.Ships;
using WriteOff.Core.Sorting;

namespace WriteOff.Game.Bay;

/// <summary>Tells the drop survey which free pieces are in the fields, and which left since it last looked.</summary>
public sealed class SurveyFeed
{
    private readonly DropSurvey _survey;
    private HashSet<Piece> _noted = [];

    public SurveyFeed(DropSurvey survey) => _survey = survey;

    /// <summary>Notes each piece of <paramref name="loose"/> as it is now, and forgets each one it lacks.</summary>
    public void Refresh(IReadOnlyList<LoosePiece> loose)
    {
        var now = loose.Select(entry => entry.Piece).ToHashSet();
        foreach (var gone in _noted.Where(piece => !now.Contains(piece)))
        {
            _survey.Forget(gone);
        }

        foreach (var entry in loose)
        {
            _survey.Note(entry);
        }

        _noted = now;
    }
}
