using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.Master.SupportActivity.Commands.Delete
{
    public class DeleteProfessionCommandValidator : AbstractValidator<DeleteSupportActivityCommand>
    {
        public DeleteProfessionCommandValidator()
        {
            RuleFor(x => x.SupportActivityId)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required");
          


            //RuleFor(x => x.ProductRate)
            //    .NotEmpty()
            //    .NotNull().WithMessage("{PropertyName} is required")
            //    .LessThan(500);

        }
    }
}
