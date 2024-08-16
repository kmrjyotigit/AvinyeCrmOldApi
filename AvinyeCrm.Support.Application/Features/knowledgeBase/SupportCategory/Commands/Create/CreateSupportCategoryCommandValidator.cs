using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.Master.SupportCategory.Commands.Create
{
    public class CreateSupportCategoryCommandValidator : AbstractValidator<CreateSupportCategoryCommand>
    {
        public CreateSupportCategoryCommandValidator()
        {
            RuleFor(x => x.SupportCategory)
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
