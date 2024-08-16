using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.knowledgeBase.SupportChildCategory.Commands.Update
{
    public class UpdateSupportChildCategoryCommandValidator : AbstractValidator<UpdateSupportChildCategoryCommand>
    {
        public UpdateSupportChildCategoryCommandValidator()
        {
            RuleFor(x => x.SupportChildCategoryId)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required");
            RuleFor(x => x.SupportChildCategory)
               .NotEmpty()
               .NotNull().WithMessage("{PropertyName} is required");


            //RuleFor(x => x.ProductRate)
            //    .NotEmpty()
            //    .NotNull().WithMessage("{PropertyName} is required")
            //    .LessThan(500);

        }
    }
}
