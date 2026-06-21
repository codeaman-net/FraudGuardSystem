using Autofac;
using Rebus.Config;
using FraudGuard.Risk.API.BackgroundServices;
using Rebus.Serialization.Json;
using Rebus.Transport;
using FraudGuard.Risk.Application.Decorators;

namespace FraudGuard.Risk.API;

public class FraudGuardRiskApiModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterType<TransactionInsertConsumer>().AsImplementedInterfaces().InstancePerDependency();

        builder.RegisterRebus((configure, context) =>
        {
            return configure.Logging(l => l.Console())
                            .Transport(t =>
                            {
                                t.UseRabbitMq("amqp://guest:guest@rabbitmq:5672", "postgres.cdc.transactions.queue")
                                 .ExchangeNames(topicExchangeName: "postgres.cdc.transactions");
                            })
                            .Serialization(s =>
                            {
                                s.UseSystemTextJson();
                            })
                            .Options(o =>
                            {
                                o.Decorate<ITransport>(c =>
                                {
                                    var transport = c.Get<ITransport>();
                                    return new HeaderInjectorTransportDecorator(transport);
                                });
                            });
        });
    }
}