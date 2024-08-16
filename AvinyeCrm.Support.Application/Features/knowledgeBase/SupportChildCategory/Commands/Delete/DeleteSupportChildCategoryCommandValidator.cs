using AvinyeCrm.Support.Application.Features.knowledgeBase.SupportChildCategory.Commands.Delete;
using AvinyeCrm.Support.Application.Features.Master.SupportCategory.Commands.Delete;
using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.Master.SupportChildCategory.Commands.Delete
{
    public class DeleteSupportChildCategoryCommandValidator : AbstractValidator<DeleteSupportChildCategoryCommand>
    {
        public DeleteSupportChildCategoryCommandValidator()
        {
            RuleFor(x => x.SupportChildCategoryId)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required");
          


            //RuleFor(x => x.ProductRate)
            //    .NotEmpty()
            //    .NotNull().WithMessage("{PropertyName} is required")
            //    .LessThan(500);

        }
    }
}
