using Autofac;
using Autofac.Extensions.DependencyInjection;
using FastEndpoints;
using FraudGuard.Transaction.Application;
using FraudGuard.Transaction.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddFastEndpoints();

builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                     .AddEnvironmentVariables();

builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());

builder.Host.ConfigureContainer<ContainerBuilder>(containerBuilder =>
{
    containerBuilder.RegisterModule(new FraudGuardTransactionApplicationModule());
    containerBuilder.RegisterModule(new FraudGuardTransactionInfrastructureModule());
});

Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;

var app = builder.Build();

app.UseHttpsRedirection();
app.UseFastEndpoints(config =>
{
    config.Endpoints.RoutePrefix = "transaction";
    config.Endpoints.Filter = ep =>
    {
        if (ep.Verbs.Contains("GET") || ep.Verbs.Contains("PUT") || ep.Verbs.Contains("PATCH"))
        {
            return true;
        }
        return false;
    };
});

app.Run();
