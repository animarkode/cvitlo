namespace Cvitlo.Resumes.Application.Features.Resumes.UpdateTemplate;

public static class UpdateTemplateMapper
{
    public static UpdateTemplateCommand MapToCommand(this UpdateTemplateRequest request, Guid userId)
    {
        return new UpdateTemplateCommand(request.ResumeId, userId, request.Template!);
    }
}
