using Cvitlo.Documents.PublicApi.Resumes;
using FastEndpoints;
using FluentValidation;

namespace Cvitlo.Resumes.Application.Features.Resumes.UpdateTemplate;

public class UpdateTemplateValidator : Validator<UpdateTemplateRequest>
{
    public UpdateTemplateValidator()
    {
        RuleFor(x => x.Template)
            .NotEmpty().WithMessage("'Template' must not be empty.")
            .Must(ResumeTemplates.IsKnown).WithMessage("'Template' is not a known template.");
    }
}
