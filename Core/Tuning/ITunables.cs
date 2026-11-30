namespace WriteOff.Core.Tuning;

/// <summary>
/// The tunable numbers of one system, read from that system's data file under <c>Data/</c>.
/// </summary>
public interface ITunables
{
    /// <summary>Returns one message per unusable value, and nothing when every value is usable.</summary>
    IEnumerable<string> Problems();
}
