using FraudGuard.Transaction.Domain.Entities;

namespace FraudGuard.Transaction.Domain.Repositories;

public interface IRepository<T> where T: class, IEntity, new()
{
    int Execute(string command, object? parameters = null);
    Task<int> ExecuteAsync(string command, object? parameters = null);
    R? ExecuteScalar<R>(string command, object? parameters = null);
    Task<R?> ExecuteScalarAsync<R>(string command, object? parameters = null);
    T? QueryFirstOrDefault(string query, object? parameters = null);
    Task<T?> QueryFirstOrDefaultAsync(string query, object? parameters = null);
    IEnumerable<T>? Query(string query, object? parameters = null);
    Task<IEnumerable<T>?> QueryAsync(string query, object? parameters = null);
}