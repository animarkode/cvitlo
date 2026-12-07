using Cvitlo.Documents.PublicApi.Resumes;

namespace Cvitlo.Documents.Application.Rendering;

internal interface IResumeRenderer
{
    string TemplateId { get; }

    DocumentFormat Format { get; }

    Task<Stream> RenderAsync(ResumeDocument resume, CancellationToken ct);
}
