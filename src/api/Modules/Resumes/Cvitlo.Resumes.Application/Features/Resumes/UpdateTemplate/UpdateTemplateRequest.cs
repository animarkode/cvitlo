namespace Cvitlo.Resumes.Application.Features.Resumes.UpdateTemplate;

public record UpdateTemplateRequest(Guid ResumeId, string? Template);
