using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.Master.ContactType.Commands.Update
{
    public class UpdateContactTypeCommandValidator : AbstractValidator<UpdateContactTypeCommand>
    {
        public UpdateContactTypeCommandValidator()
        {
            RuleFor(x => x.ContactType)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required");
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
