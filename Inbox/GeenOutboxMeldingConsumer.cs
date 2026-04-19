using Contracts;
using MassTransit;

namespace Inbox;

public class GeenOutboxMeldingConsumer : IConsumer<GeenOutboxMelding>
{
    private readonly ILogger<GeenOutboxMeldingConsumer> _logger;

    public GeenOutboxMeldingConsumer(ILogger<GeenOutboxMeldingConsumer> logger)
    {
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<GeenOutboxMelding> context)
    {
        _logger.LogInformation("Start");
        using var scope2 = _logger.BeginScope(new List<KeyValuePair<string, object>>
        {
            new("ConsumerName", GetType().Name),
        });
        await Task.Delay(5000);
        _logger.LogInformation("{Greeting}", context.Message.Greeting);
        await context.Publish(new FinaleMelding(context.Message.Greeting));
        _logger.LogInformation("End");
    }
}