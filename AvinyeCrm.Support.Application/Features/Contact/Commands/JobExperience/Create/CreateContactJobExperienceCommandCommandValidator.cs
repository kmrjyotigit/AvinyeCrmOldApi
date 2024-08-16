using AvinyeCrm.Support.Application.Features.Contact.Commands.QucikContact;
using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.Contact.Commands.JobExperience.Create
{
    public class CreateContactJobExperienceCommandValidator : AbstractValidator<CreateContactJobExperienceCommand>
    {
        public CreateContactJobExperienceCommandValidator()
        {
            RuleFor(x => x.ContactPersonId)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required");




           

        }
    }
}
