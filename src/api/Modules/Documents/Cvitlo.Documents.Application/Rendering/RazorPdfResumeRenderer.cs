using Cvitlo.Documents.Application.Razor;
using Cvitlo.Documents.PublicApi.Resumes;
using Microsoft.AspNetCore.Components;

namespace Cvitlo.Documents.Application.Rendering;

internal sealed class RazorPdfResumeRenderer<TTemplate>(string templateId, IRender render) : IResumeRenderer
    where TTemplate : IComponent
{
    public string TemplateId { get; } = templateId;

    public DocumentFormat Format => DocumentFormat.Pdf;

    public async Task<Stream> RenderAsync(ResumeDocument resume, CancellationToken ct)
    {
        var parameters = new Dictionary<string, object?>(StringComparer.Ordinal) { ["Resume"] = resume };

        return await render.ToPdfAsync(async () => await render.RazorToHtmlAsync<TTemplate>(parameters, ct), ct);
    }
}
