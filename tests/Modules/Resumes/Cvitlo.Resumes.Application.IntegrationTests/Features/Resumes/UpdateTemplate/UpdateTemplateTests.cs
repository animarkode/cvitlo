using System.Net;
using Cvitlo.Documents.PublicApi.Resumes;
using Cvitlo.Resumes.Application.Features.Resumes.GetResume;
using Cvitlo.Resumes.Application.Features.Resumes.Shared;
using Cvitlo.Resumes.Application.Features.Resumes.UpdateTemplate;
using Cvitlo.Resumes.Application.IntegrationTests.Features.Shared;
using Cvitlo.Common.Testing.Http;
using FastEndpoints;
using FastEndpoints.Testing;
using Shouldly;

namespace Cvitlo.Resumes.Application.IntegrationTests.Features.Resumes.UpdateTemplate;

[Collection<CollectionResumes>]
public class UpdateTemplateTests(WebApp app) : TestBase
{
    [Fact]
    public async Task UpdateTemplate_NoToken_ShouldReturnUnauthorized()
    {
        var httpResponse = await app.Client
            .PUTAsync<UpdateTemplateEndpoint, UpdateTemplateRequest>(
                new UpdateTemplateRequest(Guid.NewGuid(), ResumeTemplates.Modern));

        httpResponse.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Theory]
    [InlineData(ResumeTemplates.Modern)]
    [InlineData(ResumeTemplates.Classic)]
    public async Task UpdateTemplate_KnownTemplate_ShouldStoreIt(string template)
    {
        var ct = TestContext.Current.CancellationToken;
        var accessToken = await ResumesTestHelper.SignInAsFirstUserAsync(app, ct);
        var resume = await ResumesTestHelper.CreateResumeAsync(app.Client, accessToken, ct: ct);

        var updateResponse = await app.Client
            .WithAuthToken(accessToken)
            .PUTAsync<UpdateTemplateEndpoint, UpdateTemplateRequest>(
                new UpdateTemplateRequest(resume.Id, template));

        updateResponse.StatusCode.ShouldBe(HttpStatusCode.NoContent);

        var (_, stored) = await app.Client
            .WithAuthToken(accessToken)
            .GETAsync<GetResumeEndpoint, GetResumeRequest, ResumeResponse>(new GetResumeRequest(resume.Id));

        stored.Template.ShouldBe(template);
    }

    [Fact]
    public async Task GetResume_NewResume_ShouldUseTheDefaultTemplate()
    {
        var ct = TestContext.Current.CancellationToken;
        var accessToken = await ResumesTestHelper.SignInAsFirstUserAsync(app, ct);
        var resume = await ResumesTestHelper.CreateResumeAsync(app.Client, accessToken, ct: ct);

        var (_, stored) = await app.Client
            .WithAuthToken(accessToken)
            .GETAsync<GetResumeEndpoint, GetResumeRequest, ResumeResponse>(new GetResumeRequest(resume.Id));

        stored.Template.ShouldBe(ResumeTemplates.Default);
    }

    [Fact]
    public async Task UpdateTemplate_UnknownTemplate_ShouldReturnBadRequest()
    {
        var ct = TestContext.Current.CancellationToken;
        var accessToken = await ResumesTestHelper.SignInAsFirstUserAsync(app, ct);
        var resume = await ResumesTestHelper.CreateResumeAsync(app.Client, accessToken, ct: ct);

        var (httpResponse, response) = await app.Client
            .WithAuthToken(accessToken)
            .PUTAsync<UpdateTemplateEndpoint, UpdateTemplateRequest, ErrorResponse>(
                new UpdateTemplateRequest(resume.Id, "nope"));

        httpResponse.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        response.Errors.ShouldContainKey("template");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task UpdateTemplate_EmptyValue_ShouldReturnBadRequest(string value)
    {
        var ct = TestContext.Current.CancellationToken;
        var accessToken = await ResumesTestHelper.SignInAsFirstUserAsync(app, ct);
        var resume = await ResumesTestHelper.CreateResumeAsync(app.Client, accessToken, ct: ct);

        var (httpResponse, response) = await app.Client
            .WithAuthToken(accessToken)
            .PUTAsync<UpdateTemplateEndpoint, UpdateTemplateRequest, ErrorResponse>(
                new UpdateTemplateRequest(resume.Id, value));

        httpResponse.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        response.Errors.ShouldContainKey("template");
    }

    [Fact]
    public async Task UpdateTemplate_OtherUsersResume_ShouldReturnForbidden()
    {
        var ct = TestContext.Current.CancellationToken;
        var ownerToken = await ResumesTestHelper.SignInAsFirstUserAsync(app, ct);
        var intruderToken = await ResumesTestHelper.SignInAsUserAsync(app, 1, ct);
        var resume = await ResumesTestHelper.CreateResumeAsync(app.Client, ownerToken, ct: ct);

        var httpResponse = await app.Client
            .WithAuthToken(intruderToken)
            .PUTAsync<UpdateTemplateEndpoint, UpdateTemplateRequest>(
                new UpdateTemplateRequest(resume.Id, ResumeTemplates.Modern));

        httpResponse.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }
}
