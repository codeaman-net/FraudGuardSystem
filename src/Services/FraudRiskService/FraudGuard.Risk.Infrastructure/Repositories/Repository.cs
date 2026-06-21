using System.Linq.Expressions;
using FraudGuard.Risk.Domain.Entities;
using FraudGuard.Risk.Domain.Repositories;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver;

namespace FraudGuard.Risk.Infrastructure.Repositories;

public class Repository<T> : IRepository<T> where T : class, IEntity, new()
{
    private readonly IMongoCollection<T> collection;

    public Repository(IConfiguration configuration, string collectionName)
    {
        var client = new MongoClient(configuration.GetConnectionString("MongoDb"));
        var database = client.GetDatabase("FraudRiskAnalysis");
        
        collection = database.GetCollection<T>(collectionName, new MongoCollectionSettings(){});
    }

    public async Task CreateAsync(T entity) => await collection.InsertOneAsync(entity);

    public async Task<T> GetAsync(Expression<Func<T, bool>> expression) => await collection.Find(expression).FirstOrDefaultAsync();

    public async Task<IEnumerable<T>> ListAsync(Expression<Func<T, bool>> expression) => await collection.Find(expression).ToListAsync();

    public async Task UpdateAsync(T entity, Expression<Func<T, bool>> expression)  => await collection.ReplaceOneAsync(expression, entity);
}