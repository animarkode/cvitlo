using Cvitlo.Documents.PublicApi.Resumes;

namespace Cvitlo.Documents.Application.Razor.Extensions;

public static class SkillGrouping
{
    /// <summary>Groups skills by trimmed category in first-appearance order; the uncategorized group comes last with a null category.</summary>
    public static IReadOnlyList<SkillGroup> GroupByCategory(this IEnumerable<SkillDocument> skills)
    {
        var named = new List<(string Category, List<string> Names)>();
        var uncategorized = new List<string>();

        foreach (var skill in skills)
        {
            var name = skill.Name?.Trim();
            if (string.IsNullOrEmpty(name))
            {
                continue;
            }

            var category = skill.Category?.Trim();
            if (string.IsNullOrEmpty(category))
            {
                uncategorized.Add(name);
                continue;
            }

            var index = named.FindIndex(g => string.Equals(g.Category, category, StringComparison.OrdinalIgnoreCase));
            if (index < 0)
            {
                named.Add((category, [name]));
                continue;
            }

            named[index].Names.Add(name);
        }

        var groups = named.Select(g => new SkillGroup(g.Category, g.Names)).ToList();
        if (uncategorized.Count > 0)
        {
            groups.Add(new SkillGroup(null, uncategorized));
        }

        return groups;
    }
}
