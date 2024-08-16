using AvinyeCrm.Support.Application.Features.knowledgeBase.SupportChildCategory.Commands.Create;
using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.Master.SupportChildCategory.Commands.Create
{
    public class CreateSupportChildCategoryCommandValidator : AbstractValidator<CreateSupportChildCategoryCommand>
    {
        public CreateSupportChildCategoryCommandValidator()
        {
            RuleFor(x => x.SupportChildCategory)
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
