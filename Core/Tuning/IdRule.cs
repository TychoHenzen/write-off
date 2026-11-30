namespace WriteOff.Core.Tuning;

/// <summary>What a data file's ids of one kind must look like, such as a material's <c>ferrous</c>.</summary>
public sealed class IdRule
{
    private readonly string _rule;

    /// <param name="noun">The kind of id, for messages, such as material.</param>
    /// <param name="example">A valid id of that kind, for messages.</param>
    public IdRule(string noun, string example) =>
        _rule = $"a {noun} must be a non-empty string, such as \"{example}\"";

    /// <summary>A problem for each id in <paramref name="ids"/> that is missing, empty or white space.</summary>
    public IEnumerable<string> Blank(string name, IEnumerable<string?> ids) =>
        ids.Where(string.IsNullOrWhiteSpace).Select(_ => string.Concat(name, ": ", _rule));
}
