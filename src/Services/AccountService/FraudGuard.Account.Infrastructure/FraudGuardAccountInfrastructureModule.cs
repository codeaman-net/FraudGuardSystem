using Autofac;
using FraudGuard.Account.Application.Abstractions;
using FraudGuard.Account.Domain.Repositories;
using FraudGuard.Account.Infrastructure.Caching;
using FraudGuard.Account.Infrastructure.Repositories.PostgreSql;

namespace FraudGuard.Account.Infrastructure;

public class FraudGuardAccountInfrastructureModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterType<AccountRepository>().As<IAccountRepository>().InstancePerLifetimeScope();
        builder.RegisterType<RedisCacheService>().As<ICacheService>().InstancePerLifetimeScope();
    }
}