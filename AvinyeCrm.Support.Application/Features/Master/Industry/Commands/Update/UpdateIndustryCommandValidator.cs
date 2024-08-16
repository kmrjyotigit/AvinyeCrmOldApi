using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.Master.Industry.Commands.Update
{
    public class UpdateIndustryCommandValidator : AbstractValidator<UpdateIndustryCommand>
    {
        public UpdateIndustryCommandValidator()
        {
            RuleFor(x => x.Industry)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required");
            RuleFor(x => x.MasterIndustryId)
               .NotEmpty()
               .NotNull().WithMessage("{PropertyName} is required");


            //RuleFor(x => x.ProductRate)
            //    .NotEmpty()
            //    .NotNull().WithMessage("{PropertyName} is required")
            //    .LessThan(500);

        }
    }
}
