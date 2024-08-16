using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.Organization.Commands.InlineUpdate
{
    public class InlineUpdateOrganizationCommandValidator : AbstractValidator<InlineUpdateOrganizationCommand>
    {
        public InlineUpdateOrganizationCommandValidator()
        {
            RuleFor(x => x.FieldName)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required");

            RuleFor(x => x.FieldValue)
               .NotEmpty()
               .NotNull().WithMessage("{PropertyName} is required");
            RuleFor(x => x.OrganizationId)
              .NotEmpty()
              .NotNull().WithMessage("{PropertyName} is required");




        }
    }
}
