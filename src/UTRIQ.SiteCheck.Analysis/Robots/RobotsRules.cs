using System.Text.RegularExpressions;

namespace UTRIQ.SiteCheck.Analysis.Robots;

/// <summary>Minimal RFC 9309-compatible allow/disallow policy; longest matching rule wins.</summary>
public sealed class RobotsRules
{
    private sealed record Rule(bool Allow, string Pattern);
    private sealed record Group(List<string> Agents, List<Rule> Rules);
    private readonly List<Group> _groups = [];
    public List<string> SitemapUrls { get; } = [];

    public static RobotsRules Parse(string content)
    {
        var result = new RobotsRules();
        var agents = new List<string>();
        var rules = new List<Rule>();
        void Finish()
        {
            if (agents.Count > 0)
                result._groups.Add(new Group([.. agents], [.. rules]));
            agents.Clear();
            rules.Clear();
        }
        foreach (var raw in content.Split('\n'))
        {
            var line = raw.Split('#', 2)[0].Trim();
            if (line.Length == 0) continue;
            var colon = line.IndexOf(':');
            if (colon <= 0) continue;
            var directive = line[..colon].Trim().ToLowerInvariant();
            var value = line[(colon + 1)..].Trim();
            if (directive == "user-agent")
            {
                if (rules.Count > 0) Finish();
                if (value.Length > 0) agents.Add(value);
            }
            else if (directive == "sitemap")
            {
                if (Uri.TryCreate(value, UriKind.Absolute, out var sitemap) &&
                    sitemap.Scheme is "https" or "http") result.SitemapUrls.Add(sitemap.ToString());
            }
            else if (agents.Count > 0 && value.Length > 0 &&
                     directive is "allow" or "disallow")
            {
                rules.Add(new Rule(directive == "allow", value));
            }
        }
        Finish();
        return result;
    }

    public bool IsAllowed(Uri url, string userAgent = "UTRIQSiteCheck")
    {
        var matches = _groups.SelectMany(g => g.Agents.Select(a => (agent: a, rules: g.Rules)))
            .Where(x => x.agent == "*" || userAgent.Contains(x.agent, StringComparison.OrdinalIgnoreCase))
            .ToArray();
        var specificity = matches.Where(x => x.agent != "*")
            .Select(x => x.agent.Length).DefaultIfEmpty(0).Max();
        var candidates = matches.Where(x => specificity == 0
            ? x.agent == "*" : x.agent != "*" && x.agent.Length == specificity)
            .SelectMany(x => x.rules);
        // Robots paths are case sensitive; query string is part of the match.
        var path = url.PathAndQuery;
        var winner = candidates
            .Where(x => Match(path, x.Pattern))
            .OrderByDescending(x => x.Pattern.Replace("*", "").Replace("$", "").Length)
            .ThenByDescending(x => x.Allow)
            .FirstOrDefault();
        return winner?.Allow ?? true;
    }

    private static bool Match(string path, string pattern)
    {
        var ending = pattern.EndsWith('$');
        var body = ending ? pattern[..^1] : pattern;
        var regex = "^" + Regex.Escape(body).Replace("\\*", ".*") + (ending ? "$" : "");
        return Regex.IsMatch(path, regex, RegexOptions.CultureInvariant,
            TimeSpan.FromMilliseconds(100));
    }
}
