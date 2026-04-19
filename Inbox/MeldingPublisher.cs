using Contracts;
using MassTransit;

namespace Inbox;

public class MeldingPublisher
{
    private readonly IPublishEndpoint _publishEndpoint;

    public MeldingPublisher(IPublishEndpoint publishEndpoint)
    {
        _publishEndpoint = publishEndpoint;
    }

    public async Task PublishMelding(string greeting, CancellationToken cancellationToken)
    {
        await _publishEndpoint.Publish(new TweedeMelding(greeting),
            cancellationToken);
    }
}