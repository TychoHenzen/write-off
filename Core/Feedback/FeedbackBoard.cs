using System.Text.Json;

namespace WriteOff.Core.Feedback;

/// <summary>The Write-Off Project board, where a filed issue waits in Backlog to be refined.</summary>
public static class FeedbackBoard
{
    // GitHub's node ids for the board, its Status field, and that field's Backlog option.
    private const string BoardId = "PVT_kwHOAFboXs4Bt4_-";
    private const string StatusFieldId = "PVTSSF_lAHOAFboXs4Bt4_-zhsAHVc";
    private const string BacklogOptionId = "9e5e1259";

    private const string NotOnBoard = "the issue is not on the Write-Off board";

    private const string ItemsQuery =
        "query($url: URI!) { resource(url: $url) { ... on Issue { "
        + "projectItems(first: 10) { nodes { id project { id } } } } } }";

    private static readonly JsonSerializerOptions Options = new() { PropertyNameCaseInsensitive = true };

    /// <summary>
    /// Sets the Status of the issue's item on the board to Backlog. Returns why it could not, or null when it did.
    /// </summary>
    public static string? SetBacklog(string address, IGitHubCli gitHub)
    {
        try
        {
            // ASSUMPTION: gh has put the new issue on the board by the time it returns, so one lookup finds the item.
            var itemId = BoardItemId(gitHub.Run(ItemsArguments(address)));
            if (string.IsNullOrEmpty(itemId))
            {
                return NotOnBoard;
            }

            gitHub.Run(BacklogArguments(itemId));
            return null;
        }
        // A typed read leaves a member the reply lacks null and fails on a wrong type with a JsonException, so these
        // two are the only ways this can fail.
        catch (Exception failure) when (failure is GitHubCliException or JsonException)
        {
            return failure.Message;
        }
    }

    /// <summary>The arguments that make <c>gh</c> set a board item's Status to Backlog.</summary>
    public static IReadOnlyList<string> BacklogArguments(string itemId) =>
    [
        "project", "item-edit",
        "--id", itemId,
        "--project-id", BoardId,
        "--field-id", StatusFieldId,
        "--single-select-option-id", BacklogOptionId,
    ];

    /// <summary>The arguments that make <c>gh</c> list the board items of the issue at the address.</summary>
    private static IReadOnlyList<string> ItemsArguments(string address) =>
        ["api", "graphql", "-f", $"query={ItemsQuery}", "-f", $"url={address}"];

    /// <summary>The id of the issue's item on the board, or null when the reply names none.</summary>
    private static string? BoardItemId(string reply)
    {
        var nodes = JsonSerializer.Deserialize<ItemsReply>(reply, Options)?.Data?.Resource?.ProjectItems?.Nodes;
        return nodes?.FirstOrDefault(node => node?.Project?.Id == BoardId)?.Id;
    }

    // The parts of the items reply that name an item and its board. A member the reply lacks is null.
    private sealed record ItemsReply(ReplyData? Data);

    private sealed record ReplyData(ReplyIssue? Resource);

    private sealed record ReplyIssue(ReplyItems? ProjectItems);

    private sealed record ReplyItems(IReadOnlyList<ReplyItem?>? Nodes);

    private sealed record ReplyItem(string? Id, ReplyProject? Project);

    private sealed record ReplyProject(string? Id);
}
