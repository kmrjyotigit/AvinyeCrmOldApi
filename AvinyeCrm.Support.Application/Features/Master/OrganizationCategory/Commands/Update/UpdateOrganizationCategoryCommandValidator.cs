using AvinyeCrm.Support.Application.Features.Master.OrganizationType.Commands.Update;
using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.Master.OrganizationCategory.Commands.Update
{
    public class UpdateOrganizationCategoryCommandValidator : AbstractValidator<UpdateOrganizationCategoryCommand>
    {
        public UpdateOrganizationCategoryCommandValidator()
        {
            RuleFor(x => x.OrganizationCategoryId)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required");
            RuleFor(x => x.OrganizationCategory)
               .NotEmpty()
               .NotNull().WithMessage("{PropertyName} is required");


            //RuleFor(x => x.ProductRate)
            //    .NotEmpty()
            //    .NotNull().WithMessage("{PropertyName} is required")
            //    .LessThan(500);

        }
    }
}
