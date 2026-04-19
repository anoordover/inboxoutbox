using Contracts;
using MassTransit;

namespace Inbox;

public class TweedeMeldingConsumer : IConsumer<TweedeMelding>
{
    private readonly IBus _bus;
    private readonly ILogger<TweedeMeldingConsumer> _logger;

    public TweedeMeldingConsumer(IBus bus,
        ILogger<TweedeMeldingConsumer> logger)
    {
        _bus = bus;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<TweedeMelding> context)
    {
        _logger.LogInformation("Start");
        using var scope2 = _logger.BeginScope(new List<KeyValuePair<string, object>>
        {
            new("ConsumerName", GetType().Name),
        });
        await Task.Delay(5000);
        _logger.LogInformation("{Greeting}", context.Message.Greeting);
        await _bus.Publish(new GeenOutboxMelding(context.Message.Greeting), context.CancellationToken);
        _logger.LogInformation("End");
    }
}