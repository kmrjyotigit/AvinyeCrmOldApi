using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.Master.Profession.Commands.Delete
{
    public class DeleteProfessionCommandValidator : AbstractValidator<DeleteProfessionCommand>
    {
        public DeleteProfessionCommandValidator()
        {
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
