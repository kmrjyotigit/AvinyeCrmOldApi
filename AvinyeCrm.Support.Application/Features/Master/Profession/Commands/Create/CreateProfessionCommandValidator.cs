
using AvinyeCrm.Support.Application.Features.Master.Profession.Commands.Create;
using FluentValidation;

namespace AvinyeCrm.Crm.Application.Features.Master.Profession.Commands.Create
{
    public class CreateProfessionCommandValidator : AbstractValidator<CreateProfessionCommand>
    {
        public CreateProfessionCommandValidator()
        {
            RuleFor(x => x.Profession)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required");
                //.Length(2, 10).WithMessage("{PropertyName} is between 2 and 10");

            //RuleFor(x => x.ProductRate)
            //    .NotEmpty()
            //    .NotNull().WithMessage("{PropertyName} is required")
            //    .LessThan(500);

        }
    }
}
