using WriteOff.Core.Feedback;
using WriteOff.UnitTests.Support;
using Xunit;

namespace WriteOff.UnitTests.Feedback;

public sealed class GitHubCliExceptionTests
{
    [Fact]
    [Trait("Example", "E3")]
    public static void File_NoGitHubLogin_GivesTheReasonInsteadOfFailing()
    {
        // gh exits with code 4 when the machine has no GitHub login.
        var gitHub = new FailingGitHub(
            new GitHubCliException(4, "To get started with GitHub CLI, please run:  gh auth login"));

        FeedbackFiling filing = FeedbackIssue.File(Reports.Report(), "user://feedback/20261201-133012-345", gitHub);

        Assert.Equal("no GitHub login on this machine", filing.Problem);
    }

    [Theory]
    [Trait("Example", "E3")]
    [InlineData("error connecting to api.github.com\ncheck your internet connection or https://githubstatus.com")]
    [InlineData("Post \"https://api.github.com/graphql\": proxyconnect tcp: EOF")]
    [InlineData("Post \"https://api.github.com/graphql\": dial tcp 140.82.112.6:443: i/o error")]
    [InlineData("connectex: No connection could be made because the target machine actively refused it.")]
    [InlineData("lookup api.github.com: no such host")]
    [InlineData("Post \"https://api.github.com/graphql\": net/http: TLS handshake Timeout")]
    [InlineData("Could not resolve host: api.github.com")]
    public static void Reason_GitHubNotReached_SaysThereIsNoNetwork(string printed)
    {
        var failure = new GitHubCliException(1, printed);

        var reason = failure.Reason;

        Assert.Equal("no network connection", reason);
    }

    [Fact]
    [Trait("Example", "E3")]
    public static void Reason_GhDidNotStart_SaysItIsNotInstalled()
    {
        var failure = GitHubCliException.NotStarted("The system cannot find the file specified.");

        var reason = failure.Reason;

        Assert.Equal("the GitHub command-line tool (gh) is not installed", reason);
    }

    [Theory]
    [Trait("Example", "E3")]
    [InlineData("HTTP 401: Bad credentials (https://api.github.com/graphql)")]
    [InlineData("GraphQL: Could not resolve to a Repository with the name 'TychoHenzen/write-off'.")]
    public static void Reason_AnyOtherFailure_GivesTheExitCodeAndNoneOfGhsText(string printed)
    {
        var failure = new GitHubCliException(1, printed);

        var reason = failure.Reason;

        Assert.Equal("GitHub refused the request (gh exit 1)", reason);
    }
}
