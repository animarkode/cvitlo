using Cvitlo.Documents.PublicApi.Resumes;
using FastEndpoints;
using FluentValidation;

namespace Cvitlo.Resumes.Application.Features.Resumes.CreateResume;

public class CreateResumeValidator : Validator<CreateResumeRequest>
{
    public CreateResumeValidator()
    {
        RuleFor(x => x.Template)
            .Must(ResumeTemplates.IsKnown).WithMessage("'Template' is not a known template.")
            .When(x => x.Template is not null);
    }
}
