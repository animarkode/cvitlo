using Cvitlo.Documents.PublicApi.Resumes;
using Microsoft.AspNetCore.Components;

namespace Cvitlo.Documents.PublicApi;

public interface IDocumentsModuleApi
{
    /// <summary>Throws <see cref="ArgumentOutOfRangeException"/> for an unregistered template and format, so callers validate ids first.</summary>
    Task<Stream> RenderResumeAsync(
        ResumeDocument resume,
        string templateId,
        DocumentFormat format,
        CancellationToken ct);

    /// <summary>Identifies the compiled template, so a cache of its output can be dropped when the template changes.</summary>
    string TemplateVersion(string templateId);

    /// <summary>Renders a Razor component to HTML, for documents and email bodies alike.</summary>
    Task<string> RenderToHtmlAsync<TComponent>(
        IReadOnlyDictionary<string, object?> parameters,
        CancellationToken ct)
        where TComponent : IComponent;
}
