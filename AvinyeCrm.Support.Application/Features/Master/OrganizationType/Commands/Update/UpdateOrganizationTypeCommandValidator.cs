using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.Master.OrganizationType.Commands.Update
{
    public class UpdateOrganizationTypeCommandValidator : AbstractValidator<UpdateOrganizationTypeCommand>
    {
        public UpdateOrganizationTypeCommandValidator()
        {
            RuleFor(x => x.OrganizationType)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required");
            RuleFor(x => x.OrganizationTypeId)
               .NotEmpty()
               .NotNull().WithMessage("{PropertyName} is required");


            //RuleFor(x => x.ProductRate)
            //    .NotEmpty()
            //    .NotNull().WithMessage("{PropertyName} is required")
            //    .LessThan(500);

        }
    }
}
