using AvinyeCrm.Support.Application.Features.Master.OrganizationCategory.Commands.Delete;
using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.Master.OrganizationGroup.Commands.Delete
{
    public class DeleteOrganizationGroupCommandValidator : AbstractValidator<DeleteOrganizationGroupCommand>
    {
        public DeleteOrganizationGroupCommandValidator()
        {
            RuleFor(x => x.OrganizationGroupId)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required");
          


            //RuleFor(x => x.ProductRate)
            //    .NotEmpty()
            //    .NotNull().WithMessage("{PropertyName} is required")
            //    .LessThan(500);

        }
    }
}
