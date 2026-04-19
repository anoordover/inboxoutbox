using Contracts;
using MassTransit;
using MassTransit.Logging;

namespace Inbox;

public class MeldingConsumer : IConsumer<Melding>
{
    private readonly ILogger<MeldingConsumer> _logger;
    private readonly InboxDbContext _inboxDbContext;
    private readonly MeldingPublisher _meldingPublisher;

    public MeldingConsumer(ILogger<MeldingConsumer> logger, InboxDbContext inboxDbContext, MeldingPublisher meldingPublisher)
    {
        _logger = logger;
        _inboxDbContext = inboxDbContext;
        _meldingPublisher = meldingPublisher;
    }

    public async Task Consume(ConsumeContext<Melding> context)
    {
        _logger.LogInformation("Start");
        using var scope2 = _logger.BeginScope(new List<KeyValuePair<string, object>>
        {
            new("ConsumerName", GetType().Name),
        });
        await Task.Delay(5000);
        _logger.LogInformation("{Greeting}", context.Message.Greeting);
        _inboxDbContext.ReceivedMessages.Add(new ReceivedMessage { Message = context.Message.Greeting });
        await _meldingPublisher.PublishMelding(context.Message.Greeting, context.CancellationToken);
        await _inboxDbContext.SaveChangesAsync(context.CancellationToken);
        _logger.LogInformation("End");
    }
}