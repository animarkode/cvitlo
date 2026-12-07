namespace Cvitlo.Resumes.Application.Features.Skills.CreateSkill;

public record CreateSkillRequest(
    Guid ResumeId,
    string? Name,
    string? Level,
    string? Category);