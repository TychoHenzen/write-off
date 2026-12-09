using System.Text.Json;

namespace WriteOff.Core.Feedback;

/// <summary>The Write-Off Project board, where a filed issue waits in Backlog to be refined.</summary>
public static class FeedbackBoard
{
    // GitHub's node ids for the board, its Status field, and that field's Backlog option.
    private const string BoardId = "PVT_kwHOAFboXs4Bt4_-";
    private const string StatusFieldId = "PVTSSF_lAHOAFboXs4Bt4_-zhsAHVc";
    private const string BacklogOptionId = "9e5e1259";

    private const string ItemsQuery =
        "query($url: URI!) { resource(url: $url) { ... on Issue { "
        + "projectItems(first: 10) { nodes { id project { id } } } } } }";

    /// <summary>
    /// Sets the Status of the issue's item on the board to Backlog. Returns why it could not, or null when it did.
    /// </summary>
    public static string? SetBacklog(string address, IGitHubCli gitHub)
    {
        try
        {
            // ASSUMPTION: gh has put the new issue on the board by the time it returns, so one lookup finds the item.
            var reply = gitHub.Run(ItemsArguments(address));
            gitHub.Run(BacklogArguments(BoardItemId(reply)));
            return null;
        }
        catch (Exception failure) when (failure is GitHubCliException or JsonException or InvalidOperationException)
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

    /// <summary>The id of the issue's item on the board, from the reply to the items query.</summary>
    private static string BoardItemId(string reply)
    {
        using var json = JsonDocument.Parse(reply);
        var items = json.RootElement.GetProperty("data").GetProperty("resource").GetProperty("projectItems");
        var item = items.GetProperty("nodes").EnumerateArray()
            .Single(node => node.GetProperty("project").GetProperty("id").GetString() == BoardId);
        return item.GetProperty("id").GetString()!;
    }
}
