using Autofac;
using FraudGuard.Transaction.Application.Services.Abstract;
using FraudGuard.Transaction.Application.Services.Concrete;

namespace FraudGuard.Transaction.Application;

public class FraudGuardTransactionApplicationModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterType<TransactionCommandService>().As<ITransactionCommandService>().InstancePerLifetimeScope();

        builder.RegisterType<TransactionQueryService>().As<ITransactionQueryService>().InstancePerLifetimeScope();
    }
}