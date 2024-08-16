using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.Master.BusinessType.Commands.Delete
{
    public class DeleteBusinessTypeCommandValidator : AbstractValidator<DeleteBusinessTypeCommand>
    {
        public DeleteBusinessTypeCommandValidator()
        {
            RuleFor(x => x.BusinessTypeId)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required");
          


            //RuleFor(x => x.ProductRate)
            //    .NotEmpty()
            //    .NotNull().WithMessage("{PropertyName} is required")
            //    .LessThan(500);

        }
    }
}
