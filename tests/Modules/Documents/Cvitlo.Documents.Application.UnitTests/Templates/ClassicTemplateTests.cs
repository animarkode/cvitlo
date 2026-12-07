using Cvitlo.Documents.Application.Templates;
using Cvitlo.Documents.PublicApi.Resumes;
using Shouldly;

namespace Cvitlo.Documents.Application.UnitTests.Templates;

public class ClassicTemplateTests
{
    private static Task<string> RenderAsync(ResumeDocument? resume)
    {
        return TemplateRenderer.RenderAsync<ClassicTemplate>(resume);
    }

    [Fact]
    public async Task Render_FullResume_ShouldRenderEverySection()
    {
        var html = await RenderAsync(ResumeBuilder.Full());

        string[] expected =
        [
            "Education", "Technical Skills &amp; Projects", "Employment History", "Certifications", "Languages",
            "Hobbies", "Ada Lovelace", "Analyst", "ada@example.com", "0501234567", "Kyiv", "Portfolio",
            "https://portfolio.example", "Seasoned engineer", "Chess", "Polytechnic", "MSc", "Odesa", "Thesis work",
            "Acme", "Backend Engineer", "Lviv", "Built engines", "OpenCourse", "Distributed Systems", "Consensus",
            "Cvitlo", "Resume builder", "cvitlo.example", "Open source", "Mathematics", "English", "C1",
            "Jan 2020", "Mar 2021"
        ];

        foreach (var value in expected)
        {
            html.ShouldContain(value);
        }
    }

    [Fact]
    public async Task Render_EmptyResume_ShouldOmitEverySectionHeading()
    {
        var html = await RenderAsync(new ResumeDocument());

        html.ShouldNotContain("class=\"section-title\"");
    }

    [Fact]
    public async Task Render_OnlyEducation_ShouldOmitOtherHeadings()
    {
        var resume = new ResumeDocument
        {
            Localization = "en-us",
            Educations = [new EducationDocument { School = "Polytechnic" }]
        };

        var html = await RenderAsync(resume);

        html.ShouldContain("Education");
        html.ShouldNotContain(">Technical Skills");
        html.ShouldNotContain(">Employment History");
        html.ShouldNotContain(">Certifications");
        html.ShouldNotContain(">Languages");
        html.ShouldNotContain(">Hobbies");
    }

    [Fact]
    public async Task Render_RichText_ShouldKeepListsAndBold()
    {
        const string rich = "<p><strong>Bold</strong></p><ul><li>First</li><li>Second</li></ul>";
        var resume = new ResumeDocument
        {
            Localization = "en-us",
            Summary = rich,
            Hobbies = rich,
            Experiences = [new ExperienceDocument { Employer = "Acme", Description = rich }]
        };

        var html = await RenderAsync(resume);

        html.Split("<strong>Bold</strong>").Length.ShouldBe(4);
        html.Split("<li>First</li>").Length.ShouldBe(4);
    }

    [Fact]
    public async Task Render_RichTextWithEncodedMarkup_ShouldNotEmitLiveTags()
    {
        const string payload = "<p>&lt;img src=x onerror=alert(1)&gt;</p>";
        var resume = new ResumeDocument { Localization = "en-us", Summary = payload, Hobbies = payload };

        var html = await RenderAsync(resume);

        html.ShouldNotContain("<img");
    }

    [Fact]
    public async Task Render_MarkupInPlainFields_ShouldBeEncoded()
    {
        const string payload = "<script>x</script>";
        var resume = new ResumeDocument
        {
            Localization = "en-us",
            Person = new PersonDocument { Firstname = payload, JobTitle = payload },
            Skills = [new SkillDocument { Name = payload, Category = payload }],
            Educations = [new EducationDocument { School = payload }]
        };

        var html = await RenderAsync(resume);

        html.ShouldNotContain("<script>");
    }

    [Fact]
    public async Task Render_Skills_ShouldGroupByCategoryInOrder()
    {
        var resume = new ResumeDocument
        {
            Localization = "en-us",
            Skills =
            [
                new SkillDocument { Name = "Docker" },
                new SkillDocument { Name = "C#", Category = "Programming" },
                new SkillDocument { Name = "Redis", Category = "Databases" },
                new SkillDocument { Name = "SQL", Category = "Programming" }
            ]
        };

        var html = await RenderAsync(resume);

        var programming = html.IndexOf("Programming: ", StringComparison.Ordinal);
        var databases = html.IndexOf("Databases: ", StringComparison.Ordinal);
        var other = html.IndexOf("Other: ", StringComparison.Ordinal);
        programming.ShouldBeGreaterThan(-1);
        databases.ShouldBeGreaterThan(programming);
        other.ShouldBeGreaterThan(databases);
        html.ShouldContain("C#, SQL");
    }

    [Fact]
    public async Task Render_UncategorizedSkillsOnly_ShouldRenderWithoutLabel()
    {
        var resume = new ResumeDocument
        {
            Localization = "en-us",
            Skills = [new SkillDocument { Name = "Git" }, new SkillDocument { Name = "Docker" }]
        };

        var html = await RenderAsync(resume);

        html.ShouldContain("Git, Docker");
        html.ShouldNotContain("Other");
    }

    [Theory]
    [InlineData(true, false, "Jan 2020 – Present")]
    [InlineData(true, true, "Jan 2020 – Mar 2021")]
    [InlineData(false, true, "Mar 2021")]
    public async Task Render_Period_ShouldShowPresentForOpenRanges(bool hasStart, bool hasEnd, string expected)
    {
        var resume = new ResumeDocument
        {
            Localization = "en-us",
            Experiences =
            [
                new ExperienceDocument
                {
                    Employer = "Acme",
                    StartDate = hasStart ? new DateOnly(2020, 1, 15) : null,
                    EndDate = hasEnd ? new DateOnly(2021, 3, 20) : null
                }
            ]
        };

        var html = await RenderAsync(resume);

        System.Net.WebUtility.HtmlDecode(html).ShouldContain(expected);
    }

    [Fact]
    public async Task Render_EntryWithOnlyEmployer_ShouldNotRenderEmptyRoleLine()
    {
        var resume = new ResumeDocument
        {
            Localization = "en-us",
            Experiences = [new ExperienceDocument { Employer = "Acme" }]
        };

        var html = await RenderAsync(resume);

        html.ShouldContain("class=\"org\"");
        html.ShouldNotContain("class=\"role\"");
        System.Net.WebUtility.HtmlDecode(html).ShouldNotContain(" — ");
    }

    [Fact]
    public async Task Render_Project_ShouldShowTaglineAndLinkedUrl()
    {
        var resume = new ResumeDocument
        {
            Localization = "en-us",
            Projects = [new ProjectDocument { Name = "Cvitlo", Tagline = "Personal SaaS", Url = "https://cvitlo.example/" }]
        };

        var html = await RenderAsync(resume);

        html.ShouldContain("Personal SaaS");
        System.Net.WebUtility.HtmlDecode(html).ShouldContain(" — ");
        html.ShouldContain("href=\"https://cvitlo.example/\"");
    }

    [Fact]
    public async Task Render_ProjectWithNonHttpUrl_ShouldNotLinkIt()
    {
        var resume = new ResumeDocument
        {
            Localization = "en-us",
            Projects = [new ProjectDocument { Name = "P", Url = "javascript:alert(1)" }]
        };

        var html = await RenderAsync(resume);

        html.ShouldNotContain("href=\"javascript:");
    }

    [Fact]
    public async Task Render_LinkWithNonHttpUri_ShouldNotEmitHref()
    {
        var resume = new ResumeDocument
        {
            Localization = "en-us",
            Links = [new LinkDocument { Label = "x", Uri = "javascript:alert(1)" }]
        };

        var html = await RenderAsync(resume);

        html.ShouldNotContain("href=\"javascript:");
    }

    [Theory]
    [InlineData("uk-ua", "Сертифікати")]
    [InlineData("pl-pl", "Certyfikaty")]
    [InlineData("en-us", "Certifications")]
    public async Task Render_Localization_ShouldTranslateHeadings(string localization, string heading)
    {
        var resume = new ResumeDocument
        {
            Localization = localization,
            Courses = [new CourseDocument { Name = "Course" }]
        };

        var html = await RenderAsync(resume);

        System.Net.WebUtility.HtmlDecode(html).ShouldContain(heading);
    }
}
