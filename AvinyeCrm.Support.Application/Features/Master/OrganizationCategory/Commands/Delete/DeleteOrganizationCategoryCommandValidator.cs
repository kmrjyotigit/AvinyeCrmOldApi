using AvinyeCrm.Support.Application.Features.Master.OrganizationType.Commands.Delete;
using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.Master.OrganizationCategory.Commands.Delete
{
    public class DeleteOrganizationCategoryCommandValidator : AbstractValidator<DeleteOrganizationCategoryCommand>
    {
        public DeleteOrganizationCategoryCommandValidator()
        {
            RuleFor(x => x.OrganizationCategoryId)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required");
          


            //RuleFor(x => x.ProductRate)
            //    .NotEmpty()
            //    .NotNull().WithMessage("{PropertyName} is required")
            //    .LessThan(500);

        }
    }
}
