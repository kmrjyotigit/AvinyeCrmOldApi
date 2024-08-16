using AvinyeCrm.Crm.Application.Features.Master.SupportGroup.Commands.Update;
using FluentValidation;

namespace AvinyeCrm.Crm.Application.Features.Master.SupportType.Commands.Update
{
    public class UpdateSupportTypeCommandValidator : AbstractValidator<UpdateSupportTypeCommand>
    {
        public UpdateSupportTypeCommandValidator()
        {
            RuleFor(x => x.supportTypeGlobalId)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required");
            RuleFor(x => x.supportType)
               .NotEmpty()
               .NotNull().WithMessage("{PropertyName} is required");


            //RuleFor(x => x.ProductRate)
            //    .NotEmpty()
            //    .NotNull().WithMessage("{PropertyName} is required")
            //    .LessThan(500);

        }
    }
}
