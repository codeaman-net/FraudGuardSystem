using Autofac;
using FraudGuard.Account.Application.Services.Abstract;
using FraudGuard.Account.Application.Services.Cache;
using FraudGuard.Account.Application.Services.Concrete;

namespace FraudGuard.Account.Application;

public class FraudGuardAccountApplicationModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterType<AccountCommandService>().As<IAccountCommandService>().InstancePerLifetimeScope();
        builder.RegisterType<AccountQuerySevice>().As<IAccountQueryService>().InstancePerLifetimeScope();

        builder.RegisterDecorator<CachedAccountQuerySevice, IAccountQueryService>();
    }
}