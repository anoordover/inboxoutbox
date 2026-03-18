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
        await Task.Delay(5000);
        _logger.LogInformation("{Greeting}", context.Message.Greeting);
        _inboxDbContext.ReceivedMessages.Add(new ReceivedMessage { Message = context.Message.Greeting });
        await _inboxDbContext.SaveChangesAsync(context.CancellationToken);
    }
}