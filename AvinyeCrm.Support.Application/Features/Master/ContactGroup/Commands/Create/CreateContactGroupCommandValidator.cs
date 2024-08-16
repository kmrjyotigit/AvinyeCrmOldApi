
using AvinyeCrm.Support.Application.Features.Master.ContactGroup.Commands.Create;
using FluentValidation;

namespace AvinyeCrm.Crm.Application.Features.Master.ContactGroup.Commands.Create
{
    public class CreateContactGroupCommandValidator : AbstractValidator<CreateContactGroupCommand>
    {
        public CreateContactGroupCommandValidator()
        {
            RuleFor(x => x.ContactGroup)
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
