namespace Cvitlo.Documents.PublicApi.Resumes;

public record SkillDocument
{
    public string? Name { get; init; }

    public string? Category { get; init; }

    public string? Level { get; init; }
}
