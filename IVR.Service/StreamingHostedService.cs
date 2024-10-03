using Microsoft.Extensions.Hosting;

namespace IVR.Service;

public class StreamingHostedService(CallEventService callEventService) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await callEventService.StartListeningToStream();
    }
}