using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.Master.Industry.Commands.Delete
{
    public class DeleteIndustryCommandValidator : AbstractValidator<DeleteIndustryCommand>
    {
        public DeleteIndustryCommandValidator()
        {
            RuleFor(x => x.IndustryId)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required");
        }
    }
}
