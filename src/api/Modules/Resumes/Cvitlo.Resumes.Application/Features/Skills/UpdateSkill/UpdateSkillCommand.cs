using ErrorOr;
using FastEndpoints;

namespace Cvitlo.Resumes.Application.Features.Skills.UpdateSkill;

public record UpdateSkillCommand(
    Guid Id,
    Guid ResumeId,
    string? Name,
    string? Level,
    string? Category) : ICommand<ErrorOr<bool>>;