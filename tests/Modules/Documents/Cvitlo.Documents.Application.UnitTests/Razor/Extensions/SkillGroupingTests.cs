using Cvitlo.Documents.Application.Razor.Extensions;
using Cvitlo.Documents.PublicApi.Resumes;
using Shouldly;

namespace Cvitlo.Documents.Application.UnitTests.Razor.Extensions;

public class SkillGroupingTests
{
    [Fact]
    public void GroupByCategory_MixedSkills_ShouldKeepFirstAppearanceOrderAndPutUncategorizedLast()
    {
        SkillDocument[] skills =
        [
            new() { Name = "Docker" },
            new() { Name = "C#", Category = "Programming" },
            new() { Name = "Redis", Category = "Databases" },
            new() { Name = "SQL", Category = "Programming" }
        ];

        var groups = skills.GroupByCategory();

        groups.Select(g => g.Category).ShouldBe(["Programming", "Databases", null]);
        groups[0].Names.ShouldBe(["C#", "SQL"]);
        groups[2].Names.ShouldBe(["Docker"]);
    }

    [Fact]
    public void GroupByCategory_CategoriesDifferingByWhitespaceOrCase_ShouldMergeIntoOneGroup()
    {
        SkillDocument[] skills =
        [
            new() { Name = "C#", Category = " Programming " },
            new() { Name = "SQL", Category = "programming" }
        ];

        var groups = skills.GroupByCategory();

        groups.Count.ShouldBe(1);
        groups[0].Category.ShouldBe("Programming");
        groups[0].Names.ShouldBe(["C#", "SQL"]);
    }

    [Fact]
    public void GroupByCategory_BlankCategoryOrName_ShouldTreatBlankCategoryAsUncategorizedAndSkipBlankNames()
    {
        SkillDocument[] skills =
        [
            new() { Name = "Git", Category = "  " },
            new() { Name = "  ", Category = "Tools" },
            new() { Name = null }
        ];

        var groups = skills.GroupByCategory();

        groups.Count.ShouldBe(1);
        groups[0].Category.ShouldBeNull();
        groups[0].Names.ShouldBe(["Git"]);
    }

    [Fact]
    public void GroupByCategory_NoSkills_ShouldReturnNoGroups()
    {
        new List<SkillDocument>().GroupByCategory().ShouldBeEmpty();
    }
}
