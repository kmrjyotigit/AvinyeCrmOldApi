//
// using AvinyeCrm.Support.Application.Features.Master.ContactGroup.Commands.Update;
// using FluentValidation;
//
// namespace AvinyeCrm.Crm.Application.Features.Master.ContactGroup.Commands.Update
// {
//     public class UpdateContactGroupCommandValidator : AbstractValidator<UpdateContactGroupCommand>
//     {
//         public UpdateContactGroupCommandValidator()
//         {
//             RuleFor(x => x.ContactGroup)
//                 .NotEmpty()
//                 .NotNull().WithMessage("{PropertyName} is required");
//             RuleFor(x => x.ContactGroupId)
//                .NotEmpty()
//                .NotNull().WithMessage("{PropertyName} is required");
//
//
//             //RuleFor(x => x.ProductRate)
//             //    .NotEmpty()
//             //    .NotNull().WithMessage("{PropertyName} is required")
//             //    .LessThan(500);
//
//         }
//     }
// }
