using System.Net;
using Cvitlo.Documents.PublicApi;
using Cvitlo.Documents.PublicApi.Resumes;
using Cvitlo.Resumes.Application.Features.Documents.DownloadDocument;
using Cvitlo.Resumes.Application.Features.Documents.GenerateDocument;
using Cvitlo.Resumes.Application.Features.Documents.Shared;
using Cvitlo.Resumes.Application.Features.Persons.CreatePerson;
using Cvitlo.Resumes.Application.Features.Persons.UpdatePerson;
using Cvitlo.Resumes.Application.Features.Skills.CreateSkill;
using Cvitlo.Resumes.Application.IntegrationTests.Features.Shared;
using Cvitlo.Resumes.Application.IntegrationTests.Features.Shared.Data;
using Cvitlo.Resumes.Domain.Entities;
using Cvitlo.Common.Testing.Http;
using FastEndpoints;
using FastEndpoints.Testing;
using Cvitlo.Resumes.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Shouldly;

namespace Cvitlo.Resumes.Application.IntegrationTests.Features.Documents.Caching;

[Collection<CollectionResumes>]
public class ResumePdfCacheTests(WebApp app) : TestBase
{
    [Fact]
    public async Task DownloadDocument_Twice_ShouldRenderOnce()
    {
        app.Services.GetRequiredService<IDocumentsModuleApi>().ClearReceivedCalls();
        var ct = TestContext.Current.CancellationToken;
        var accessToken = await ResumesTestHelper.SignInAsFirstUserAsync(app, ct);
        var resume = await ResumesTestHelper.CreateResumeAsync(app.Client, accessToken, ct: ct);

        await app.Client
            .WithAuthToken(accessToken)
            .POSTAsync<CreatePersonEndpoint, CreatePersonRequest, CreatePersonResponse>(
                new CreatePersonRequestFaker(resume.Id).Generate());

        await app.Client
            .WithAuthToken(accessToken)
            .GETAsync<DownloadDocumentEndpoint, DocumentRequest>(new DocumentRequest(resume.Id));

        var secondResponse = await app.Client
            .WithAuthToken(accessToken)
            .GETAsync<DownloadDocumentEndpoint, DocumentRequest>(new DocumentRequest(resume.Id));

        secondResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
        AssertRenderCount(1);
    }

    [Fact]
    public async Task GenerateDocument_AfterDownload_ShouldReuseRenderedPdf()
    {
        app.Services.GetRequiredService<IDocumentsModuleApi>().ClearReceivedCalls();
        var ct = TestContext.Current.CancellationToken;
        var accessToken = await ResumesTestHelper.SignInAsFirstUserAsync(app, ct);
        var resume = await ResumesTestHelper.CreateResumeAsync(app.Client, accessToken, ct: ct);

        await app.Client
            .WithAuthToken(accessToken)
            .POSTAsync<CreatePersonEndpoint, CreatePersonRequest, CreatePersonResponse>(
                new CreatePersonRequestFaker(resume.Id).Generate());

        var downloadResponse = await app.Client
            .WithAuthToken(accessToken)
            .GETAsync<DownloadDocumentEndpoint, DocumentRequest>(new DocumentRequest(resume.Id));

        var downloadedBytes = await downloadResponse.Content.ReadAsByteArrayAsync(ct);

        var (_, generateResponse) = await app.Client
            .WithAuthToken(accessToken)
            .POSTAsync<GenerateDocumentEndpoint, DocumentRequest, GenerateDocumentResponse>(
                new DocumentRequest(resume.Id));

        Convert.FromBase64String(generateResponse.Base64Pdf).ShouldBe(downloadedBytes);
        AssertRenderCount(1);
    }

    [Fact]
    public async Task DownloadDocument_AfterPersonUpdate_ShouldRenderAgain()
    {
        app.Services.GetRequiredService<IDocumentsModuleApi>().ClearReceivedCalls();
        var ct = TestContext.Current.CancellationToken;
        var accessToken = await ResumesTestHelper.SignInAsFirstUserAsync(app, ct);
        var resume = await ResumesTestHelper.CreateResumeAsync(app.Client, accessToken, ct: ct);

        var (_, person) = await app.Client
            .WithAuthToken(accessToken)
            .POSTAsync<CreatePersonEndpoint, CreatePersonRequest, CreatePersonResponse>(
                new CreatePersonRequestFaker(resume.Id).Generate());

        await app.Client
            .WithAuthToken(accessToken)
            .GETAsync<DownloadDocumentEndpoint, DocumentRequest>(new DocumentRequest(resume.Id));

        var updateResponse = await app.Client
            .WithAuthToken(accessToken)
            .PUTAsync<UpdatePersonEndpoint, UpdatePersonRequest>(
                new UpdatePersonRequest(
                    person.Id,
                    resume.Id,
                    "Updated Job Title",
                    person.Firstname,
                    person.Lastname,
                    person.Email,
                    person.Phone,
                    person.Country,
                    person.City,
                    person.Street,
                    person.PostCode,
                    person.Nationality,
                    person.DateOfBirth,
                    person.DrivingLicense));

        updateResponse.StatusCode.ShouldBe(HttpStatusCode.NoContent);

        var secondResponse = await app.Client
            .WithAuthToken(accessToken)
            .GETAsync<DownloadDocumentEndpoint, DocumentRequest>(new DocumentRequest(resume.Id));

        secondResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
        AssertRenderCount(2);
    }

    [Fact]
    public async Task DownloadDocument_AfterSkillCreate_ShouldRenderAgain()
    {
        app.Services.GetRequiredService<IDocumentsModuleApi>().ClearReceivedCalls();
        var ct = TestContext.Current.CancellationToken;
        var accessToken = await ResumesTestHelper.SignInAsFirstUserAsync(app, ct);
        var resume = await ResumesTestHelper.CreateResumeAsync(app.Client, accessToken, ct: ct);

        await app.Client
            .WithAuthToken(accessToken)
            .POSTAsync<CreatePersonEndpoint, CreatePersonRequest, CreatePersonResponse>(
                new CreatePersonRequestFaker(resume.Id).Generate());

        await app.Client
            .WithAuthToken(accessToken)
            .GETAsync<DownloadDocumentEndpoint, DocumentRequest>(new DocumentRequest(resume.Id));

        await app.Client
            .WithAuthToken(accessToken)
            .POSTAsync<CreateSkillEndpoint, CreateSkillRequest, CreateSkillResponse>(
                new CreateSkillRequestFaker(resume.Id).Generate());

        var secondResponse = await app.Client
            .WithAuthToken(accessToken)
            .GETAsync<DownloadDocumentEndpoint, DocumentRequest>(new DocumentRequest(resume.Id));

        secondResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
        AssertRenderCount(2);
    }

    [Fact]
    public async Task DownloadDocument_AfterTemplateSwitch_ShouldRenderWithTheNewTemplate()
    {
        app.Services.GetRequiredService<IDocumentsModuleApi>().ClearReceivedCalls();
        var ct = TestContext.Current.CancellationToken;
        var accessToken = await ResumesTestHelper.SignInAsFirstUserAsync(app, ct);
        var resume = await ResumesTestHelper.CreateResumeAsync(app.Client, accessToken, ct: ct);

        await app.Client
            .WithAuthToken(accessToken)
            .POSTAsync<CreatePersonEndpoint, CreatePersonRequest, CreatePersonResponse>(
                new CreatePersonRequestFaker(resume.Id).Generate());

        await app.Client
            .WithAuthToken(accessToken)
            .GETAsync<DownloadDocumentEndpoint, DocumentRequest>(new DocumentRequest(resume.Id));

        // Written past the interceptor on purpose: only the template segment of the key can tell the entries apart.
        await using (var scope = app.Services.CreateAsyncScope())
        {
            await scope.ServiceProvider.GetRequiredService<ResumesDbContext>().Resumes
                .Where(r => r.Id == resume.Id)
                .ExecuteUpdateAsync(s => s.SetProperty(r => r.Template, ResumeTemplates.Classic), ct);
        }

        var secondResponse = await app.Client
            .WithAuthToken(accessToken)
            .GETAsync<DownloadDocumentEndpoint, DocumentRequest>(new DocumentRequest(resume.Id));

        secondResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
        AssertRenderCount(1, ResumeTemplates.Modern);
        AssertRenderCount(1, ResumeTemplates.Classic);
    }

    [Fact]
    public async Task DownloadDocument_StoredUnknownTemplate_ShouldRenderTheDefault()
    {
        app.Services.GetRequiredService<IDocumentsModuleApi>().ClearReceivedCalls();
        var ct = TestContext.Current.CancellationToken;
        var accessToken = await ResumesTestHelper.SignInAsFirstUserAsync(app, ct);
        var resume = await ResumesTestHelper.CreateResumeAsync(app.Client, accessToken, ct: ct);

        await using (var scope = app.Services.CreateAsyncScope())
        {
            await scope.ServiceProvider.GetRequiredService<ResumesDbContext>().Resumes
                .Where(r => r.Id == resume.Id)
                .ExecuteUpdateAsync(s => s.SetProperty(r => r.Template, "retired"), ct);
        }

        var response = await app.Client
            .WithAuthToken(accessToken)
            .GETAsync<DownloadDocumentEndpoint, DocumentRequest>(new DocumentRequest(resume.Id));

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        AssertRenderCount(1, ResumeTemplates.Default);
    }

    private void AssertRenderCount(int expectedCount, string templateId = ResumeTemplates.Modern)
    {
        var documentsModuleApi = app.Services.GetRequiredService<IDocumentsModuleApi>();

        _ = documentsModuleApi.Received(expectedCount).RenderResumeAsync(
            Arg.Any<ResumeDocument>(),
            templateId,
            DocumentFormat.Pdf,
            Arg.Any<CancellationToken>());
    }
}
