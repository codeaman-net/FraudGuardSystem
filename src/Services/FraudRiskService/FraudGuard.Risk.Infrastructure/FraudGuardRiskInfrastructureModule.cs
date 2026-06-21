using Autofac;
using FraudGuard.Risk.Application.Abstractions;
using FraudGuard.Risk.Domain.Repositories;
using FraudGuard.Risk.Infrastructure.Caching;
using FraudGuard.Risk.Infrastructure.Repositories.MongoDb;

namespace FraudGuard.Risk.Infrastructure;

public class FraudGuardRiskInfrastructureModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterType<HistoricalTransactionRepository>().As<IHistoricalTransactionRepository>().InstancePerLifetimeScope();
        builder.RegisterType<FraudAlertRepository>().As<IFraudAlertRepository>().InstancePerLifetimeScope();

        builder.RegisterType<RedisCacheService>().As<ICacheService>().InstancePerLifetimeScope();
    }
}