using System.Net;
using Cvitlo.Resumes.Application.Features.Skills.CreateSkill;
using Cvitlo.Resumes.Application.Features.Skills.GetSkill;
using Cvitlo.Resumes.Application.Features.Skills.UpdateSkill;
using Cvitlo.Resumes.Application.IntegrationTests.Features.Shared;
using Cvitlo.Resumes.Application.IntegrationTests.Features.Shared.Data;
using Cvitlo.Resumes.Application.IntegrationTests.Features.Skills.UpdateSkill.Data;
using Cvitlo.Common.Testing.Http;
using FastEndpoints;
using FastEndpoints.Testing;
using Shouldly;

namespace Cvitlo.Resumes.Application.IntegrationTests.Features.Skills.UpdateSkill;

[Collection<CollectionResumes>]
public class UpdateSkillTests(WebApp app) : TestBase
{
    [Fact]
    public async Task UpdateSkill_NoToken_ShouldReturnUnauthorized()
    {
        var httpResponse = await app.Client
            .PUTAsync<UpdateSkillEndpoint, UpdateSkillRequest>(
                new UpdateSkillRequest(Guid.NewGuid(), Guid.NewGuid(), "Name", "Beginner", "Programming"));

        httpResponse.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task UpdateSkill_ValidRequest_ShouldModifyFields()
    {
        var ct = TestContext.Current.CancellationToken;
        var accessToken = await ResumesTestHelper.SignInAsFirstUserAsync(app, ct);
        var resume = await ResumesTestHelper.CreateResumeAsync(app.Client, accessToken, ct: ct);

        var createRequest = new CreateSkillRequestFaker(resume.Id).Generate();

        var (_, skillResponse) = await app.Client
            .WithAuthToken(accessToken)
            .POSTAsync<CreateSkillEndpoint, CreateSkillRequest, CreateSkillResponse>(createRequest);

        var updated = new CreateSkillRequestFaker(resume.Id, seed: 42001).Generate();
        var updateRequest = new UpdateSkillRequest(
            skillResponse.Id, resume.Id,
            updated.Name, updated.Level, updated.Category);

        var updateResponse = await app.Client
            .WithAuthToken(accessToken)
            .PUTAsync<UpdateSkillEndpoint, UpdateSkillRequest>(updateRequest);

        updateResponse.StatusCode.ShouldBe(HttpStatusCode.NoContent);

        var (_, getResponse) = await app.Client
            .WithAuthToken(accessToken)
            .GETAsync<GetSkillEndpoint, GetSkillRequest, GetSkillResponse>(
                new GetSkillRequest(resume.Id, skillResponse.Id));

        getResponse.Name.ShouldBe(updated.Name);
        getResponse.Level.ShouldBe(updated.Level);
        getResponse.Category.ShouldBe(updated.Category);
    }

    [Fact]
    public async Task UpdateSkill_UnknownSkill_ShouldReturnNotFound()
    {
        var ct = TestContext.Current.CancellationToken;
        var accessToken = await ResumesTestHelper.SignInAsFirstUserAsync(app, ct);
        var resume = await ResumesTestHelper.CreateResumeAsync(app.Client, accessToken, ct: ct);

        var skill = new CreateSkillRequestFaker(resume.Id).Generate();
        var httpResponse = await app.Client
            .WithAuthToken(accessToken)
            .PUTAsync<UpdateSkillEndpoint, UpdateSkillRequest>(
                new UpdateSkillRequest(Guid.NewGuid(), resume.Id, skill.Name, skill.Level, skill.Category));

        httpResponse.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UpdateSkill_OtherUsersResume_ShouldReturnForbidden()
    {
        var ct = TestContext.Current.CancellationToken;
        var userAToken = await ResumesTestHelper.SignInAsFirstUserAsync(app, ct);
        var resume = await ResumesTestHelper.CreateResumeAsync(app.Client, userAToken, ct: ct);

        var createRequest = new CreateSkillRequestFaker(resume.Id).Generate();

        var (_, skillResponse) = await app.Client
            .WithAuthToken(userAToken)
            .POSTAsync<CreateSkillEndpoint, CreateSkillRequest, CreateSkillResponse>(createRequest);

        var userBToken = await ResumesTestHelper.SignInAsUserAsync(app, 1, ct);

        var updated = new CreateSkillRequestFaker(resume.Id, seed: 42002).Generate();
        var httpResponse = await app.Client
            .WithAuthToken(userBToken)
            .PUTAsync<UpdateSkillEndpoint, UpdateSkillRequest>(
                new UpdateSkillRequest(skillResponse.Id, resume.Id, updated.Name, updated.Level, updated.Category));

        httpResponse.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }

    [Theory]
    [ClassData(typeof(InvalidUpdateSkillData))]
    public async Task UpdateSkill_InvalidField_ShouldReturnBadRequest(
        UpdateSkillRequest invalidRequest,
        string expectedKey)
    {
        var ct = TestContext.Current.CancellationToken;
        var accessToken = await ResumesTestHelper.SignInAsFirstUserAsync(app, ct);
        var resume = await ResumesTestHelper.CreateResumeAsync(app.Client, accessToken, ct: ct);

        var createRequest = new CreateSkillRequestFaker(resume.Id).Generate();

        var (_, skillResponse) = await app.Client
            .WithAuthToken(accessToken)
            .POSTAsync<CreateSkillEndpoint, CreateSkillRequest, CreateSkillResponse>(createRequest);

        var updateRequest = invalidRequest with { Id = skillResponse.Id, ResumeId = resume.Id };

        var (httpResponse, error) = await app.Client
            .WithAuthToken(accessToken)
            .PUTAsync<UpdateSkillEndpoint, UpdateSkillRequest, ErrorResponse>(updateRequest);

        httpResponse.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        error.Errors.Keys.ShouldBe([expectedKey]);
    }

    [Fact]
    public async Task UpdateSkill_OwnResumeWithAnotherUsersItem_ShouldReturnNotFoundAndChangeNothing()
    {
        var ct = TestContext.Current.CancellationToken;
        var userAToken = await ResumesTestHelper.SignInAsFirstUserAsync(app, ct);
        var userBToken = await ResumesTestHelper.SignInAsUserAsync(app, 1, ct);
        var resumeA = await ResumesTestHelper.CreateResumeAsync(app.Client, userAToken, ct: ct);
        var resumeB = await ResumesTestHelper.CreateResumeAsync(app.Client, userBToken, ct: ct);
        var item = await CreateSkillAsync(userAToken, resumeA.Id);
        var changed = new CreateSkillRequestFaker(resumeB.Id, 72901).Generate();

        var httpResponse = await app.Client
            .WithAuthToken(userBToken)
            .PUTAsync<UpdateSkillEndpoint, UpdateSkillRequest>(
                new UpdateSkillRequest(item.Id, resumeB.Id, changed.Name, changed.Level, changed.Category));

        httpResponse.StatusCode.ShouldBe(HttpStatusCode.NotFound);

        var (_, getResponse) = await app.Client
            .WithAuthToken(userAToken)
            .GETAsync<GetSkillEndpoint, GetSkillRequest, GetSkillResponse>(
                new GetSkillRequest(resumeA.Id, item.Id));

        getResponse.Name.ShouldBe(item.Name);
    }

    private async Task<CreateSkillResponse> CreateSkillAsync(
        string accessToken,
        Guid resumeId,
        int seed = ResumesTestConstants.SkillSeed)
    {
        var (_, response) = await app.Client
            .WithAuthToken(accessToken)
            .POSTAsync<CreateSkillEndpoint, CreateSkillRequest, CreateSkillResponse>(
                new CreateSkillRequestFaker(resumeId, seed).Generate());

        return response;
    }
}
