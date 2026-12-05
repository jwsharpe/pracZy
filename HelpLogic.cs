namespace MatchZy;

// pracZy: builds the full practice command list that .help prints to the player's console.
// Fed from the [ConsoleCommand] registrations, so new practice commands show up on their own.
public static class HelpLogic
{
    // Player commands that only do something in match mode; hidden from the practice help.
    public static readonly HashSet<string> MatchOnlyCommands = new(StringComparer.OrdinalIgnoreCase)
    {
        "css_ready", "css_unready", "css_notready", "css_forceready", "css_readyrequired", "css_addreadytime",
        "css_start", "css_force", "css_forcestart", "css_restart", "css_rr", "css_endmatch", "css_forceend",
        "css_stop", "css_restore", "css_pause", "css_tech", "css_unpause", "css_fp", "css_forcepause",
        "css_fup", "css_forceunpause", "css_tac", "css_stay", "css_switch", "css_swap", "css_pick", "css_ban",
        "css_roundknife", "css_rk", "css_playout", "css_team1", "css_team2", "css_coach", "css_uncoach",
        "css_help",
    };

    // Console help sections, in display order; commands are listed in the order given here.
    // A command goes in the first section naming any of its names; unlisted ones go under "Other".
    public static readonly (string Title, string[] Commands)[] Sections =
    {
        ("Grenades", new[] { "css_rethrow", "css_rethrowsmoke", "css_rethrowflash", "css_rethrowgrenade",
            "css_rethrowmolotov", "css_rethrowdecoy", "css_last", "css_back", "css_throwindex", "css_lastindex",
            "css_delay", "css_clear", "css_noflash", "css_traj", "css_impacts" }),
        ("Lineups", new[] { "css_savenade", "css_loadnade", "css_listnades", "css_deletenade", "css_importnade",
            "css_globalnades" }),
        ("Spawns & positions", new[] { "css_spawn", "css_ctspawn", "css_tspawn", "css_bestspawn", "css_worstspawn",
            "css_bestctspawn", "css_worstctspawn", "css_besttspawn", "css_worsttspawn", "css_showspawns",
            "css_hidespawns", "css_savepos", "css_loadpos" }),
        ("Bots", new[] { "css_bot", "css_crouchbot", "css_boost", "css_crouchboost", "css_nobots" }),
        ("Session", new[] { "css_god", "css_solid", "css_timer", "css_ff", "css_fastforward",
            "css_break", "css_dryrun", "css_prac" }),
        ("Teams & map", new[] { "css_ct", "css_t", "css_spec", "css_fas", "css_map", "css_rmap" }),
    };

    // One entry per command handler: its console names (css_*), description and extra chat-only aliases.
    // Handlers with non-css_ names (server console settings) or any match-only name are left out.
    // Returns section headings followed by indented command lines.
    public static List<string> BuildCommandList(
        IEnumerable<(IReadOnlyList<string> Names, string? Description, IEnumerable<string> ChatAliases)> handlers)
    {
        var entries = handlers
            .Where(h => h.Names.Count > 0
                && h.Names.All(n => n.StartsWith("css_", StringComparison.OrdinalIgnoreCase))
                && !h.Names.Any(MatchOnlyCommands.Contains))
            .Select(h =>
            {
                string names = string.Join(" / ", h.Names
                    .Select(n => "." + n[4..].ToLowerInvariant())
                    .Concat(h.ChatAliases.Select(a => a.ToLowerInvariant()))
                    .Distinct());
                string line = string.IsNullOrWhiteSpace(h.Description) ? names : $"{names}: {h.Description}";

                int section = Sections.Length, order = 0; // default: "Other"
                for (int s = 0; s < Sections.Length; s++)
                {
                    int i = Array.FindIndex(Sections[s].Commands, c => h.Names.Contains(c, StringComparer.OrdinalIgnoreCase));
                    if (i >= 0) { section = s; order = i; break; }
                }
                return (Section: section, Order: order, Line: line);
            })
            .OrderBy(e => e.Section).ThenBy(e => e.Order).ThenBy(e => e.Line, StringComparer.Ordinal);

        var lines = new List<string>();
        foreach (var group in entries.GroupBy(e => e.Section))
        {
            lines.Add((group.Key < Sections.Length ? Sections[group.Key].Title : "Other") + ":");
            lines.AddRange(group.Select(e => "  " + e.Line));
        }
        return lines;
    }
}
