namespace WriteOff.Core.Controls;

/// <summary>Every input action and its keys, read from <c>Data/controls.json</c>, in help order.</summary>
public sealed record ControlBindings : Tuning.ITunables
{
    /// <summary>The bound actions, in help order.</summary>
    public required IReadOnlyList<ActionBinding> Actions { get; init; }

    /// <summary>The actions the help overlay has a line for, in help order.</summary>
    public IEnumerable<ActionBinding> Listed => Actions.Where(binding => binding.Listed);

    public IEnumerable<string> Problems() =>
        Actions.SelectMany(binding => binding.Problems())
            .Concat(Actions.GroupBy(binding => binding.Action)
                .Where(group => group.Count() > 1)
                .Select(group => $"{group.Key} is bound more than once"));

    /// <summary>Fails when an action the game reads has no binding.</summary>
    /// <param name="actions">The action names the game code reads.</param>
    /// <param name="source">The file name, used in the error message.</param>
    /// <exception cref="InvalidDataException">At least one action is not bound.</exception>
    public void Require(IEnumerable<string> actions, string source)
    {
        var missing = actions.Except(Actions.Select(binding => binding.Action)).ToList();
        if (missing.Count > 0)
        {
            throw new InvalidDataException($"{source}: no binding for {string.Join(", ", missing)}");
        }
    }
}
