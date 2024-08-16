using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.Master.LeadSource.Commands.Delete
{
    public class DeleteLeadSourceCommandValidator : AbstractValidator<DeleteLeadSourceCommand>
    {
        public DeleteLeadSourceCommandValidator()
        {
            RuleFor(x => x.LeadSourceId)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required");
          


            //RuleFor(x => x.ProductRate)
            //    .NotEmpty()
            //    .NotNull().WithMessage("{PropertyName} is required")
            //    .LessThan(500);

        }
    }
}
