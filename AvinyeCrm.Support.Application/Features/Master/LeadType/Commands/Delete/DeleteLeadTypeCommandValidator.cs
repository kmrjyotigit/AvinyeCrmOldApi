using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.Master.LeadType.Commands.Delete
{
    public class DeleteLeadTypeCommandValidator : AbstractValidator<DeleteLedTypeCommand>
    {
        public DeleteLeadTypeCommandValidator()
        {
            RuleFor(x => x.LeadTypeId)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required");
          


            //RuleFor(x => x.ProductRate)
            //    .NotEmpty()
            //    .NotNull().WithMessage("{PropertyName} is required")
            //    .LessThan(500);

        }
    }
}
