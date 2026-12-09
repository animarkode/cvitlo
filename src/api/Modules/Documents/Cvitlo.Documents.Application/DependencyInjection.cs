using Cvitlo.Documents.Application.Razor;
using Cvitlo.Documents.Application.Rendering;
using Cvitlo.Documents.Application.Services;
using Cvitlo.Documents.Application.Templates;
using Cvitlo.Documents.PublicApi;
using Cvitlo.Documents.PublicApi.Resumes;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Cvitlo.Documents.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddDocumentsModule(this IServiceCollection services)
    {
        services.AddSingleton<HtmlRenderer>();
        services.AddSingleton<PlaywrightService>();
        services.AddScoped<IRender, Render>();
        services.AddScoped<IDocumentsModuleApi>(sp => new DocumentsModuleApi(
            sp.GetRequiredService<IRender>(),
            sp.GetServices<IResumeRenderer>()));

        services.AddPdfResumeRenderer<ModernTemplate>(ResumeTemplates.Modern);
        services.AddPdfResumeRenderer<ClassicTemplate>(ResumeTemplates.Classic);

        return services;
    }

    private static void AddPdfResumeRenderer<TTemplate>(this IServiceCollection services, string templateId)
        where TTemplate : IComponent
    {
        services.AddScoped<IResumeRenderer>(sp =>
            new RazorPdfResumeRenderer<TTemplate>(templateId, sp.GetRequiredService<IRender>()));
    }

    public static async Task UseDocumentsModuleAsync(this IHost app)
    {
        var playwrightService = app.Services.GetRequiredService<PlaywrightService>();
        await playwrightService.InitBrowserAsync();
    }
}