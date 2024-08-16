using AvinyeCrm.Support.Application.Features.Master.SupportActivity.Commands.Update;
using FluentValidation;

namespace AvinyeCrm.Crm.Application.Features.Master.SupportActivity.Commands.Update
{
    public class UpdateOrganizationTypeCommandValidator : AbstractValidator<UpdateSupportActivityCommand>
    {
        public UpdateOrganizationTypeCommandValidator()
        {
            RuleFor(x => x.supportActivityId)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required");
            RuleFor(x => x.SupportActivity)
               .NotEmpty()
               .NotNull().WithMessage("{PropertyName} is required");


            //RuleFor(x => x.ProductRate)
            //    .NotEmpty()
            //    .NotNull().WithMessage("{PropertyName} is required")
            //    .LessThan(500);

        }
    }
}
