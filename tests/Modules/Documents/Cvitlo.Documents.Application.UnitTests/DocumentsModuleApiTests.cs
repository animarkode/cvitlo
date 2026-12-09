using Cvitlo.Documents.Application.Templates;
using Cvitlo.Documents.Application.UnitTests.Templates;
using Cvitlo.Documents.PublicApi;
using Cvitlo.Documents.PublicApi.Resumes;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;

namespace Cvitlo.Documents.Application.UnitTests;

public class DocumentsModuleApiTests
{
    [Fact]
    public async Task RenderToHtml_RegisteredModule_ShouldRenderTheTemplate()
    {
        await using var provider = new ServiceCollection().AddLogging().AddDocumentsModule().BuildServiceProvider();
        await using var scope = provider.CreateAsyncScope();
        var api = scope.ServiceProvider.GetRequiredService<IDocumentsModuleApi>();
        var parameters = new Dictionary<string, object?>(StringComparer.Ordinal) { ["Resume"] = ResumeBuilder.Full() };

        var html = await api.RenderToHtmlAsync<ModernTemplate>(parameters, TestContext.Current.CancellationToken);

        html.ShouldContain("Ada");
    }

    [Fact]
    public async Task TemplateVersion_ModernTemplate_ShouldReturnAssemblyModuleVersion()
    {
        await using var provider = new ServiceCollection().AddLogging().AddDocumentsModule().BuildServiceProvider();
        await using var scope = provider.CreateAsyncScope();
        var api = scope.ServiceProvider.GetRequiredService<IDocumentsModuleApi>();

        var version = api.TemplateVersion(ResumeTemplates.Modern);

        version.ShouldBe(typeof(ModernTemplate).Assembly.ManifestModule.ModuleVersionId.ToString());
    }

    [Fact]
    public async Task TemplateVersion_EveryKnownTemplate_ShouldResolveARenderer()
    {
        await using var provider = new ServiceCollection().AddLogging().AddDocumentsModule().BuildServiceProvider();
        await using var scope = provider.CreateAsyncScope();
        var api = scope.ServiceProvider.GetRequiredService<IDocumentsModuleApi>();

        foreach (var templateId in ResumeTemplates.All)
        {
            Should.NotThrow(() => api.TemplateVersion(templateId), $"'{templateId}' has no registered renderer");
        }
    }

    [Fact]
    public async Task TemplateVersion_UnknownTemplate_ShouldThrowArgumentOutOfRange()
    {
        await using var provider = new ServiceCollection().AddLogging().AddDocumentsModule().BuildServiceProvider();
        await using var scope = provider.CreateAsyncScope();
        var api = scope.ServiceProvider.GetRequiredService<IDocumentsModuleApi>();

        Should.Throw<ArgumentOutOfRangeException>(() => api.TemplateVersion("nope"));
    }

    [Fact]
    public async Task RenderResume_UnregisteredTemplate_ShouldThrowArgumentOutOfRange()
    {
        await using var provider = new ServiceCollection().AddLogging().AddDocumentsModule().BuildServiceProvider();
        await using var scope = provider.CreateAsyncScope();
        var api = scope.ServiceProvider.GetRequiredService<IDocumentsModuleApi>();

        await Should.ThrowAsync<ArgumentOutOfRangeException>(
            () => api.RenderResumeAsync(ResumeBuilder.Full(), "nope", DocumentFormat.Pdf, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task RenderToHtml_UnknownParameter_ShouldThrowInvalidOperation()
    {
        await using var provider = new ServiceCollection().AddLogging().AddDocumentsModule().BuildServiceProvider();
        await using var scope = provider.CreateAsyncScope();
        var api = scope.ServiceProvider.GetRequiredService<IDocumentsModuleApi>();
        var parameters = new Dictionary<string, object?>(StringComparer.Ordinal) { ["Nope"] = 1 };

        await Should.ThrowAsync<InvalidOperationException>(
            () => api.RenderToHtmlAsync<ModernTemplate>(parameters, TestContext.Current.CancellationToken));
    }
}
