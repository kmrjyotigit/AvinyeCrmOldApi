using System.Diagnostics;
using Mediator;
using MediatR;
using Microsoft.Extensions.Logging;

namespace AvinyeCrm.Support.Application.Shared.Beahaviors
{
    public class PerformanceBehaviour<TRequest, TResponse> : Mediator.IPipelineBehavior<TRequest, TResponse>
        where TRequest : Mediator.IRequest<TResponse>, IMessage
    {
        private readonly Stopwatch _timer;
        private readonly ILogger<TRequest> _logger;

        public PerformanceBehaviour(ILogger<TRequest> logger)
        {
            _timer = new Stopwatch();
            _logger = logger;
        }

        public async ValueTask<TResponse> Handle(TRequest message, CancellationToken cancellationToken, MessageHandlerDelegate<TRequest, TResponse> next)
        {
            _timer.Start();

            var response = await next(message, cancellationToken);
            var elapsedMilliseconds = _timer.ElapsedMilliseconds;

            // any request taking longer than 2 seconds should be reported
            if (elapsedMilliseconds > 2000)
            {
                var requestName = typeof(TRequest).Name;

                _logger.LogWarning("Long running request: {name} ({elapsedMilliseconds} milliseconds) {@Request}]",
                    requestName, elapsedMilliseconds, message);
            }

            return response;
        }
    }
}
