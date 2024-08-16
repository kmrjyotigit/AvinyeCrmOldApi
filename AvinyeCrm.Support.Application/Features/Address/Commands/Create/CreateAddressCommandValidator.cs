using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.Address.Commands.Create
{
    public class CreateAddressCommandValidator : AbstractValidator<CreateAddressCommand>
    {
        public CreateAddressCommandValidator()
        {
            RuleFor(x => x.Address)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required");

            RuleFor(x => x.PinCode)
               .NotEmpty()
               .NotNull().WithMessage("{PropertyName} is required");


           

        }
    }
}
