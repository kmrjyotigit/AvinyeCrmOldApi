
using AvinyeCrm.Support.Application.Features.Master.ContactType.Commands.Create;
using FluentValidation;

namespace AvinyeCrm.Crm.Application.Features.Master.ContactType.Commands.Create
{
    public class CreateContactTypeCommandValidator : AbstractValidator<CreateContactTypeCommand>
    {
        public CreateContactTypeCommandValidator()
        {
            RuleFor(x => x.ContactType)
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
