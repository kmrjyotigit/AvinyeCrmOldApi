using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.Master.Profession.Commands.Update
{
    public class UpdateOrganizationTypeCommandValidator : AbstractValidator<UpdateProfessionCommand>
    {
        public UpdateOrganizationTypeCommandValidator()
        {
            RuleFor(x => x.Profession)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required");
            RuleFor(x => x.ProfessionId)
               .NotEmpty()
               .NotNull().WithMessage("{PropertyName} is required");


            //RuleFor(x => x.ProductRate)
            //    .NotEmpty()
            //    .NotNull().WithMessage("{PropertyName} is required")
            //    .LessThan(500);

        }
    }
}
