using System.Threading.Channels;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Example.Background;

public class SampleBackgroundService(
    ILogger<SampleBackgroundService> logger,
    Channel<SampleBackgroundService.SimpleRequest> channel
) : BackgroundService
{
    public record SimpleRequest(string Id);

    public bool TryWrite(SimpleRequest request)
    {
        logger.LogDebug("New: {request}", request);
        return channel.Writer.TryWrite(request);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            logger.LogInformation("Start Receiving...");
            //- Keep looping and solving incoming requests
            await foreach (var request in channel.Reader.ReadAllAsync(stoppingToken))
            {
                logger.LogInformation("Received Request: {Id}", request.Id);
            }
        }
        catch (OperationCanceledException)
        {
            logger.LogInformation("shutdown gracefully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An unexpected error occurred.");
        }
    }
}
