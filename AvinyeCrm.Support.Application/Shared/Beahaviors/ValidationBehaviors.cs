using FluentValidation;
using MediatR;

namespace AvinyeCrm.Support.Application.Shared.Beahaviors
{
    public class ValidationBehaviors<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
        : IPipelineBehavior<TRequest, TResponse>
        where TRequest : IRequest<TResponse>
    {
        private readonly IEnumerable<IValidator<TRequest>> _validators = validators;

        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            //Pre-Processing Logic Here
            //For Example Login,Validation
            if (_validators.Any())
            {
                var validationContext = new ValidationContext<TRequest>(request);
                var result = await Task.WhenAll(_validators.Select(v => v.ValidateAsync(validationContext, cancellationToken)));
                var failers = result.SelectMany(r => r.Errors).Where(f => f != null).ToList();
                if (failers.Count > 0)
                {
                    throw new ValidationException(failers);
                }
            }
            //Next
            var response = await next();
            //Post-Processing logic here
            //For Example Response Modifaction
            return response;
        }
    }
}
