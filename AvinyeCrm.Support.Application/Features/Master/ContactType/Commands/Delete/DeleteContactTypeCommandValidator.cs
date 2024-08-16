using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.Master.ContactType.Commands.Delete
{
    public class DeleteContactTypeCommandValidator : AbstractValidator<DeleteContactTypeCommand>
    {
        public DeleteContactTypeCommandValidator()
        {
            RuleFor(x => x.ContactTypeId)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required");
          


            //RuleFor(x => x.ProductRate)
            //    .NotEmpty()
            //    .NotNull().WithMessage("{PropertyName} is required")
            //    .LessThan(500);

        }
    }
}
