using Autofac;
using Autofac.Extensions.DependencyInjection;
using FastEndpoints;
using FraudGuard.Account.Application;
using FraudGuard.Account.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                     .AddEnvironmentVariables();

builder.Services.AddStackExchangeRedisCache(option =>
{
    option.Configuration = builder.Configuration.GetConnectionString("Redis");
    option.InstanceName = "FraudGuardService";
});

builder.Services.AddFastEndpoints();

builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());

builder.Host.ConfigureContainer<ContainerBuilder>(containerBuilder =>
{
    containerBuilder.RegisterModule(new FraudGuardAccountInfrastructureModule());
    containerBuilder.RegisterModule(new FraudGuardAccountApplicationModule());
});

Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;

var app = builder.Build();

app.UseHttpsRedirection();
app.UseFastEndpoints(config =>
{
    config.Endpoints.RoutePrefix = "account";
    config.Endpoints.Filter = ep =>
    {
        if (ep.Verbs.Contains("GET") || ep.Verbs.Contains("PATCH") || ep.Verbs.Contains("PUT"))
        {
            return true;
        }

        return false;
    };
});

app.Run();
