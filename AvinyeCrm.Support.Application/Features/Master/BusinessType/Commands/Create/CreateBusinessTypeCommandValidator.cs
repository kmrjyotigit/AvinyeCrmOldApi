using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.Master.BusinessType.Commands.Create
{
    public class CreateBusinessTypeCommandValidator : AbstractValidator<CreateBusinessTypeCommand>
    {
        public CreateBusinessTypeCommandValidator()
        {
            RuleFor(x => x.BusinessType)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required");
                //.Length(2, 10).WithMessage("{PropertyName} is between 2 and 10");

            //RuleFor(x => x.ProductRate)
            //    .NotEmpty()
            //    .NotNull().WithMessage("{PropertyName} is required")
            //    .LessThan(500);

        }
    }
}
