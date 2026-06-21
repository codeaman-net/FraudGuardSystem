using FraudGuard.Risk.Domain.Entities;
using FraudGuard.Risk.Domain.Repositories;
using Microsoft.Extensions.Configuration;

namespace FraudGuard.Risk.Infrastructure.Repositories.MongoDb;

public class FraudAlertRepository(IConfiguration configuration) : Repository<FraudAlertDocument>(configuration, "FraudAlerts"), IFraudAlertRepository
{
    
}