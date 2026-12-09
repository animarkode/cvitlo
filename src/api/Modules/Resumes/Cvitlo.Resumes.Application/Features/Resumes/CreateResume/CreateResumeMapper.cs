using Cvitlo.Documents.PublicApi.Resumes;
using Cvitlo.Resumes.Domain.Entities;

namespace Cvitlo.Resumes.Application.Features.Resumes.CreateResume;

public static class CreateResumeMapper
{
    public static CreateResumeCommand MapToCommand(this CreateResumeRequest request, Guid userId)
    {
        return new CreateResumeCommand(userId, request.Localization, request.Template ?? ResumeTemplates.Default);
    }

    public static CreateResumeResponse MapToResponse(this Resume resume)
    {
        return new CreateResumeResponse(resume.Id, resume.CreatedAt, resume.Localization, resume.Template);
    }
}