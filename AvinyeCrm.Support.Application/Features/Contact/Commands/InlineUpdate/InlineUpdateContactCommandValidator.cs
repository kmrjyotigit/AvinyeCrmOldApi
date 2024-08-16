using AvinyeCrm.Support.Application.Features.Contact.Commands.InlineUpdate;
using FluentValidation;

namespace AvinyeErp.Crm.Application.Features.Contact.Commands.InlineUpdate
{
    public class InlineUpdateContactCommandValidator : AbstractValidator<InlineUpdateContactCommand>
    {
        public InlineUpdateContactCommandValidator()
        {
            RuleFor(x => x.FieldName)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required");

            RuleFor(x => x.FieldValue)
               .NotEmpty()
               .NotNull().WithMessage("{PropertyName} is required");
            RuleFor(x => x.ContactGlobalId)
              .NotEmpty()
              .NotNull().WithMessage("{PropertyName} is required");




        }
    }
}
