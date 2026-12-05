using MatchZy;

namespace MatchZy.Tests;

public class HelpLogicTests
{
    private static (IReadOnlyList<string>, string?, IEnumerable<string>) Handler(string? description, string[] names, params string[] chatAliases)
        => (names, description, chatAliases);

    [Fact]
    public void MergesConsoleNamesAndChatAliasesIntoOneLine()
    {
        var lines = HelpLogic.BuildCommandList(new[]
        {
            Handler("Throws the last thrown grenade", new[] { "css_throw", "css_rethrow" }, ".rethrow", ".rt"),
        });
        Assert.Equal(new[] { "Grenades:", "  .throw / .rethrow / .rt: Throws the last thrown grenade" }, lines);
    }

    [Fact]
    public void LeavesOutMatchOnlyAndServerConsoleCommands()
    {
        var lines = HelpLogic.BuildCommandList(new[]
        {
            Handler("Marks the player ready", new[] { "css_ready" }, ".ready", ".r"),
            Handler("Skips", new[] { "css_restart", "css_rr" }),
            Handler("Autostart mode", new[] { "matchzy_autostart_mode" }),
            Handler("Removes all thrown grenades", new[] { "css_clear" }, ".clear"),
        });
        Assert.Equal(new[] { "Grenades:", "  .clear: Removes all thrown grenades" }, lines);
    }

    [Fact]
    public void GroupsBySectionInTableOrderWithUnknownCommandsLast()
    {
        var lines = HelpLogic.BuildCommandList(new[]
        {
            Handler("A brand new command", new[] { "css_newthing" }),
            Handler(null, new[] { "css_timer" }),
            Handler("Removes all thrown grenades", new[] { "css_clear" }),
            Handler("Spawns a bot", new[] { "css_bot" }),
            Handler("Throws the last thrown grenade", new[] { "css_rethrow" }),
        });
        Assert.Equal(new[]
        {
            "Grenades:", "  .rethrow: Throws the last thrown grenade", "  .clear: Removes all thrown grenades",
            "Bots:", "  .bot: Spawns a bot",
            "Session:", "  .timer",
            "Other:", "  .newthing: A brand new command",
        }, lines);
    }
}
