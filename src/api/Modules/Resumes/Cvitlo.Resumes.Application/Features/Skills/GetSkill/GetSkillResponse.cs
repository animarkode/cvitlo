namespace Cvitlo.Resumes.Application.Features.Skills.GetSkill;

public record GetSkillResponse(
    Guid Id,
    Guid ResumeId,
    string? Name,
    string? Level,
    string? Category,
    int Order);