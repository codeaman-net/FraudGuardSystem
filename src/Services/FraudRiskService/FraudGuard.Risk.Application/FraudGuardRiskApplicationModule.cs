using Autofac;
using FraudGuard.Risk.Application.Services.Abstracts;
using FraudGuard.Risk.Application.Services.Concretes;
using FraudGuard.Risk.Application.Strategies;

namespace FraudGuard.Risk.Application;

public class FraudGuardRiskApplicationModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterType<HistoricalTransactionCommandService>().As<IHistoricalTransactionCommandService>().InstancePerLifetimeScope();
        builder.RegisterType<FraudAlertCommandService>().As<IFraudAlertCommandService>().InstancePerLifetimeScope();
        
        builder.RegisterType<FraudAlertQueryService>().As<IFraudAlertQueryService>().InstancePerLifetimeScope();

        builder.RegisterType<HighValueTransactionStrategy>().AsSelf().InstancePerLifetimeScope();
        builder.RegisterType<LocationAnomalyStrategy>().AsSelf().InstancePerLifetimeScope();
        builder.RegisterType<MidnightAnomalyStrategy>().AsSelf().InstancePerLifetimeScope();
        builder.RegisterType<NewBeneficiaryRiskStrategy>().AsSelf().InstancePerLifetimeScope();
        builder.RegisterType<RapidDrainAttemptStrategy>().AsSelf().InstancePerLifetimeScope();
        builder.RegisterType<VelocityCheckStrategy>().AsSelf().InstancePerLifetimeScope();
    }
}