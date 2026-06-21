using Autofac;
using Autofac.Extensions.DependencyInjection;
using FastEndpoints;
using FraudGuard.Risk.API;
using FraudGuard.Risk.Application;
using FraudGuard.Risk.Infrastructure;
using Rebus.Bus;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                     .AddEnvironmentVariables();

builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());

builder.Host.ConfigureContainer<ContainerBuilder>(containerBuilder =>
{
    containerBuilder.RegisterModule(new FraudGuardRiskApiModule());
    containerBuilder.RegisterModule(new FraudGuardRiskApplicationModule());
    containerBuilder.RegisterModule(new FraudGuardRiskInfrastructureModule());
});

builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration.GetConnectionString("Redis");
    options.InstanceName = "FraudGuardService";
});

builder.Services.AddFastEndpoints();


var app = builder.Build();

app.UseHttpsRedirection();

app.UseFastEndpoints(config =>
{
    config.Endpoints.RoutePrefix = "analysis";
    config.Endpoints.Filter = ep =>
    {
        if (ep.Verbs.Contains("GET") || ep.Verbs.Contains("PATCH"))
        {
            return true;
        }

        return false;
    };
});

var bus = app.Services.GetRequiredService<IBus>();

await bus.Advanced.Topics.Subscribe("#");

app.Run();
