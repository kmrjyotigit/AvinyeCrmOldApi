using AvinyeCrm.Support.Application.Features.Master.OrganizationType.Commands.Delete;
using FluentValidation;

namespace AvinyeCrm.Crm.Application.Features.Master.OrganizationType.Commands.Delete
{
    public class DeleteOrganizationTypeCommandValidator : AbstractValidator<DeleteOrganizationTypeCommand>
    {
        public DeleteOrganizationTypeCommandValidator()
        {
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
