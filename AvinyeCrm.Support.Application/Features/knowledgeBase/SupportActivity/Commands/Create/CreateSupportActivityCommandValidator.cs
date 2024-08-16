using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.Master.SupportActivity.Commands.Create
{
    public class CreateProfessionCommandValidator : AbstractValidator<CreateSupportActivityCommand>
    {
        public CreateProfessionCommandValidator()
        {
            RuleFor(x => x.SupportActivity)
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
