// using AvinyeCrm.Crm.Application.Features.Master.BusinessType.Commands.Create;
//
// using FluentValidation;
//
// namespace AvinyeCrm.Crm.Application.Features.SupportTicket.Commands.ShortActivity
// {
//     public class CreateBusinessTypeCommandValidator : AbstractValidator<CreateTicketShortActivityCommand>
//     {
//         public CreateBusinessTypeCommandValidator()
//         {
//             RuleFor(x => x.companyCode)
//                 .NotEmpty()
//                 .NotNull().WithMessage("{PropertyName} is required");
//                 //.Length(2, 10).WithMessage("{PropertyName} is between 2 and 10");
//
//             //RuleFor(x => x.ProductRate)
//             //    .NotEmpty()
//             //    .NotNull().WithMessage("{PropertyName} is required")
//             //    .LessThan(500);
//
//         }
//     }
// }
