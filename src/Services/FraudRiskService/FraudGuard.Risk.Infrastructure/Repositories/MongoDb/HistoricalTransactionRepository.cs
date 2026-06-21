using FraudGuard.Risk.Domain.Entities;
using FraudGuard.Risk.Domain.Repositories;
using Microsoft.Extensions.Configuration;

namespace FraudGuard.Risk.Infrastructure.Repositories.MongoDb;

public class HistoricalTransactionRepository(IConfiguration configuration) : Repository<HistoricalTransactionDocument>(configuration, "HistoricalTransactions"), IHistoricalTransactionRepository
{
    
}