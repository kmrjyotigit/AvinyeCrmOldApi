using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.Master.BusinessType.Commands.Update
{
    public class UpdateBusinessTypeCommandValidator : AbstractValidator<UpdateBusinessTypeCommand>
    {
        public UpdateBusinessTypeCommandValidator()
        {
            RuleFor(x => x.BusinessType)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required");
            RuleFor(x => x.BusinessTypeId)
               .NotEmpty()
               .NotNull().WithMessage("{PropertyName} is required");


            //RuleFor(x => x.ProductRate)
            //    .NotEmpty()
            //    .NotNull().WithMessage("{PropertyName} is required")
            //    .LessThan(500);

        }
    }
}
