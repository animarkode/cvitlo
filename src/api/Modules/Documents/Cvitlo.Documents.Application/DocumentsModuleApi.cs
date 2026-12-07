using Cvitlo.Documents.Application.Razor;
using Cvitlo.Documents.Application.Rendering;
using Cvitlo.Documents.PublicApi;
using Cvitlo.Documents.PublicApi.Resumes;
using Microsoft.AspNetCore.Components;

namespace Cvitlo.Documents.Application;

internal sealed class DocumentsModuleApi(IRender render, IEnumerable<IResumeRenderer> registeredRenderers)
    : IDocumentsModuleApi
{
    // Every template is compiled into this assembly, so its build id changes whenever any template does.
    private static readonly string TemplatesBuild = typeof(DocumentsModuleApi).Assembly.ManifestModule.ModuleVersionId.ToString();

    private readonly IReadOnlyList<IResumeRenderer> _renderers = registeredRenderers.ToList();

    public async Task<Stream> RenderResumeAsync(
        ResumeDocument resume,
        string templateId,
        DocumentFormat format,
        CancellationToken ct)
    {
        var renderer = _renderers.FirstOrDefault(r =>
            string.Equals(r.TemplateId, templateId, StringComparison.Ordinal) && r.Format == format)
            ?? throw new ArgumentOutOfRangeException(nameof(templateId), templateId, $"No {format} renderer is registered for this template.");

        return await renderer.RenderAsync(resume, ct);
    }

    public string TemplateVersion(string templateId)
    {
        if (!_renderers.Any(r => string.Equals(r.TemplateId, templateId, StringComparison.Ordinal)))
        {
            throw new ArgumentOutOfRangeException(nameof(templateId), templateId, null);
        }

        return TemplatesBuild;
    }

    public async Task<string> RenderToHtmlAsync<TComponent>(
        IReadOnlyDictionary<string, object?> parameters,
        CancellationToken ct)
        where TComponent : IComponent
    {
        return await render.RazorToHtmlAsync<TComponent>(parameters, ct);
    }
}
