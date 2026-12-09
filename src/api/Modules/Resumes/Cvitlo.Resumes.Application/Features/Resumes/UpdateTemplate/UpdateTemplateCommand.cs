using ErrorOr;
using FastEndpoints;

namespace Cvitlo.Resumes.Application.Features.Resumes.UpdateTemplate;

public record UpdateTemplateCommand(Guid Id, Guid UserId, string Template) : ICommand<ErrorOr<bool>>;
