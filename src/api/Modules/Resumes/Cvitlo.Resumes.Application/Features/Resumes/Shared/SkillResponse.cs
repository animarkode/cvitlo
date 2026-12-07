namespace Cvitlo.Resumes.Application.Features.Resumes.Shared;

public record SkillResponse(Guid Id, string? Name, string? Level, string? Category, int Order);
