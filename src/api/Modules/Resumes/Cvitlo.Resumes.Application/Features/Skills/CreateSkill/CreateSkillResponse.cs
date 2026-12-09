namespace Cvitlo.Resumes.Application.Features.Skills.CreateSkill;

public record CreateSkillResponse(
    Guid Id,
    Guid ResumeId,
    string? Name,
    string? Level,
    string? Category,
    int Order);