using Autofac;
using FraudGuard.Transaction.Domain.Repositories;
using FraudGuard.Transaction.Infrastructure.Repositories.PostgreSql;

namespace FraudGuard.Transaction.Infrastructure;

public class FraudGuardTransactionInfrastructureModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterType<TransactionRepository>().As<ITransactionRepository>().InstancePerLifetimeScope();
    }
}