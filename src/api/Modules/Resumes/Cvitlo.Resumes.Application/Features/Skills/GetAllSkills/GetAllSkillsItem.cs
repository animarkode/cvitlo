namespace Cvitlo.Resumes.Application.Features.Skills.GetAllSkills;

public record GetAllSkillsItem(
    Guid Id,
    Guid ResumeId,
    string? Name,
    string? Level,
    string? Category,
    int Order);
