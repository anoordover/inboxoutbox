using Contracts;
using MassTransit;

namespace Inbox;

public class MeldingConsumer : IConsumer<Melding>
{
    private readonly ILogger<MeldingConsumer> _logger;
    private readonly InboxDbContext _inboxDbContext;

    public MeldingConsumer(ILogger<MeldingConsumer> logger, InboxDbContext inboxDbContext)
    {
        _logger = logger;
        _inboxDbContext = inboxDbContext;
    }

    public async Task Consume(ConsumeContext<Melding> context)
    {
        using var scope2 = _logger.BeginScope(new List<KeyValuePair<string, object>>
        {
            new("ConsumerName", GetType().Name),
        });
        await Task.Delay(5000);
        _logger.LogInformation("{Greeting}", context.Message.Greeting);
        _inboxDbContext.ReceivedMessages.Add(new ReceivedMessage { Message = context.Message.Greeting });
        await context.Publish(new TweedeMelding(context.Message.Greeting),
            context.CancellationToken);
        await _inboxDbContext.SaveChangesAsync(context.CancellationToken);
    }
}