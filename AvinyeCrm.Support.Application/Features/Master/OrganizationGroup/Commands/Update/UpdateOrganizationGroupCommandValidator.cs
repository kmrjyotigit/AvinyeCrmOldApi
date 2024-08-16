using AvinyeCrm.Support.Application.Features.Master.OrganizationCategory.Commands.Update;
using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.Master.OrganizationGroup.Commands.Update
{
    public class UpdateOrganizationGroupCommandValidator : AbstractValidator<UpdateOrganizationGroupCommand>
    {
        public UpdateOrganizationGroupCommandValidator()
        {
            RuleFor(x => x.OrganizationGroupId)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required");
            RuleFor(x => x.MasterOrganizationGroupId)
               .NotEmpty()
               .NotNull().WithMessage("{PropertyName} is required");


            //RuleFor(x => x.ProductRate)
            //    .NotEmpty()
            //    .NotNull().WithMessage("{PropertyName} is required")
            //    .LessThan(500);

        }
    }
}
