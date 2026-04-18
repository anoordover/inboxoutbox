using MassTransit;

namespace Inbox;

public class TweedeMeldingConsumerDefinition : ConsumerDefinition<TweedeMeldingConsumer>
{
    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<TweedeMeldingConsumer> consumerConfigurator,
        IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(r => r.Intervals(10, 50, 100, 1000, 1000, 1000, 1000, 1000));
        endpointConfigurator.UseEntityFrameworkOutbox<InboxDbContext>(context);
    }
}