using WriteOff.Core.Saves;

namespace WriteOff.Core.Story;

/// <summary>
/// The corkboard of what the player found. Found items pin themselves, grouped by the ship they came from, and the
/// player links two pins with string. The board holds no idea of a right answer, so nothing is ever marked solved.
/// </summary>
public sealed class EvidenceBoard
{
    private readonly List<Pin> _pins = [];
    private readonly List<PinString> _strings = [];

    public IReadOnlyList<Pin> Pins => _pins;

    public IReadOnlyList<PinString> Strings => _strings;

    /// <summary>The pin the player picked up to draw a string from, or null while none is picked.</summary>
    public PinId? Held { get; private set; }

    /// <summary>The pins grouped by ship, the ship found first on the left, each group in the order found.</summary>
    public IReadOnlyList<PinGroup> Groups =>
        [.. _pins.GroupBy(pin => pin.Ship).Select(group => new PinGroup(group.Key, [.. group]))];

    /// <summary>The board as a save keeps it. The pin in hand is not kept.</summary>
    public SavedBoard Saved() => new() { Pins = [.. _pins], Strings = [.. _strings] };

    /// <summary>
    /// Pins each of <paramref name="words"/> that was found on <paramref name="ship"/> and is not pinned yet.
    /// </summary>
    /// <returns>The pins this added, none when the player had found all of it before.</returns>
    public IReadOnlyList<Pin> Find(PinShip ship, IEnumerable<string> words)
    {
        var added = new List<Pin>();
        foreach (var text in words.Where(text => !_pins.Any(pin => pin.Ship == ship && pin.Words == text)))
        {
            var pin = new Pin(new PinId(_pins.Count), ship, text);
            _pins.Add(pin);
            added.Add(pin);
        }

        return added;
    }

    /// <summary>
    /// The player pressing use on <paramref name="pin"/>: the first press picks the pin up, a second press on another
    /// pin draws a string between the two, and a second press on the same pin puts it down again.
    /// </summary>
    /// <returns>The string drawn, or null when this press only picked a pin up, put it down, or met a string that
    /// already ran there.</returns>
    public PinString? Use(PinId pin)
    {
        if (Held is not { } from)
        {
            Held = pin;
            return null;
        }

        Held = null;
        return from == pin ? null : Link(from, pin);
    }

    /// <summary>The board a save kept.</summary>
    /// <exception cref="InvalidDataException">A pin is out of order, or a string ends on no pin.</exception>
    public static EvidenceBoard From(SavedBoard saved)
    {
        var problems = saved.Problems().ToList();
        if (problems.Count > 0)
        {
            throw new InvalidDataException($"The saved board is damaged at {string.Join(", ", problems)}.");
        }

        var board = new EvidenceBoard();
        board._pins.AddRange(saved.Pins);
        board._strings.AddRange(saved.Strings);
        return board;
    }

    private PinString? Link(PinId from, PinId to)
    {
        if (_strings.Any(drawn => drawn.Joins(from, to)))
        {
            return null;
        }

        var made = new PinString(from, to);
        _strings.Add(made);
        return made;
    }
}
