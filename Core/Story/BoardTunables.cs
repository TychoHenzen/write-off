using WriteOff.Core.Tuning;

namespace WriteOff.Core.Story;

/// <summary>How far the player reaches to the board, and how its groups lay out, from <c>Data/board.json</c>.</summary>
public sealed record BoardTunables : ITunables
{
    /// <summary>How far from the suit the player's hand reaches a pin, in metres.</summary>
    public required float Reach { get; init; }

    /// <summary>How long the notice that something was pinned shows, in seconds.</summary>
    public required double NoticeSeconds { get; init; }

    /// <summary>The width of the column one ship's pins hang in, in metres.</summary>
    public required float ColumnWidth { get; init; }

    /// <summary>The width of one pinned card, in metres. It is narrower than a column.</summary>
    public required float CardWidth { get; init; }

    /// <summary>The height of one pinned card, in metres. It is shorter than a row.</summary>
    public required float CardHeight { get; init; }

    /// <summary>The distance from one card's middle to the next one's below it, in metres.</summary>
    public required float RowSpacing { get; init; }

    /// <summary>The height of the line that names a ship over its column, in metres.</summary>
    public required float HeadingHeight { get; init; }

    /// <summary>The cork left bare around the columns, in metres.</summary>
    public required float Margin { get; init; }

    /// <summary>The columns the cork has before any ship is found, so that the board is never a sliver.</summary>
    public required int MinColumns { get; init; }

    /// <summary>
    /// The most columns one band of the cork holds, so the cork never grows wider than this however many ships are
    /// found. A ship past it starts a new band below.
    /// </summary>
    public required int MaxColumns { get; init; }

    /// <summary>The rows of cards the cork has at least.</summary>
    public required int MinRows { get; init; }

    public IEnumerable<string> Problems() =>
        TuningChecks.Positive("reach", Reach)
            .Concat(TuningChecks.Positive("notice_seconds", NoticeSeconds))
            .Concat(TuningChecks.Positive("column_width", ColumnWidth))
            .Concat(TuningChecks.Positive("card_width", CardWidth))
            .Concat(TuningChecks.Positive("card_height", CardHeight))
            .Concat(TuningChecks.Positive("row_spacing", RowSpacing))
            .Concat(TuningChecks.Positive("heading_height", HeadingHeight))
            .Concat(TuningChecks.Positive("margin", Margin))
            .Concat(TuningChecks.Positive("min_columns", MinColumns))
            .Concat(TuningChecks.Positive("min_rows", MinRows))
            .Concat(MaxColumns >= MinColumns ? [] : ["max_columns must be at least min_columns"])
            .Concat(CardWidth < ColumnWidth ? [] : ["card_width must be less than column_width"])
            .Concat(CardHeight < RowSpacing ? [] : ["card_height must be less than row_spacing"]);
}
