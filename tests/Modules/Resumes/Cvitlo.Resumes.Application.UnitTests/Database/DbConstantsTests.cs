using Cvitlo.Documents.PublicApi.Resumes;
using Cvitlo.Resumes.Infrastructure.Database;
using Shouldly;

namespace Cvitlo.Resumes.Application.UnitTests.Database;

public class DbConstantsTests
{
    [Fact]
    public void DefaultTemplate_ShouldMatchTheDocumentsDefault()
    {
        DbConstants.DefaultTemplate.ShouldBe(ResumeTemplates.Default);
    }
}
