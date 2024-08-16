using AvinyeCrm.Support.Application.Features.Master.SupportCategory.Commands.Delete;
using FluentValidation;

namespace AvinyeCrm.Crm.Application.Features.Master.SupportCategory.Commands.Delete
{
    public class DeleteSupportCategoryCommandValidator : AbstractValidator<DeleteSupportCategoryCommand>
    {
        public DeleteSupportCategoryCommandValidator()
        {
            RuleFor(x => x.SupportCategoryId)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required");
          


            //RuleFor(x => x.ProductRate)
            //    .NotEmpty()
            //    .NotNull().WithMessage("{PropertyName} is required")
            //    .LessThan(500);

        }
    }
}
