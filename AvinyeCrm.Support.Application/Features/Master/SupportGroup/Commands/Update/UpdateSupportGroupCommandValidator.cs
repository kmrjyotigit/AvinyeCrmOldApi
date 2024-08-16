using AvinyeCrm.Crm.Application.Features.Master.SupportCategory.Commands.Update;
using FluentValidation;

namespace AvinyeCrm.Crm.Application.Features.Master.SupportGroup.Commands.Update
{
    public class UpdateSupportGroupCommandValidator : AbstractValidator<UpdateSupportGroupCommand>
    {
        public UpdateSupportGroupCommandValidator()
        {
            RuleFor(x => x.supportGroupId)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required");
            RuleFor(x => x.supportGroup)
               .NotEmpty()
               .NotNull().WithMessage("{PropertyName} is required");


            //RuleFor(x => x.ProductRate)
            //    .NotEmpty()
            //    .NotNull().WithMessage("{PropertyName} is required")
            //    .LessThan(500);

        }
    }
}
