using AvinyeCrm.Support.Application.Features.Master.OrganizationType.Commands.Create;
using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.Master.OrganizationCategory.Commands.Create
{
    public class CreateOrganizationCategoryCommandValidator : AbstractValidator<CreateOrganizationCategoryCommand>
    {
        public CreateOrganizationCategoryCommandValidator()
        {
            RuleFor(x => x.OrganizationCategory)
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
