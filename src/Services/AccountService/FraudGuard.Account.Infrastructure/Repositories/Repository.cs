using Dapper;
using FraudGuard.Account.Domain.Entities;
using FraudGuard.Account.Domain.Repositories;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace FraudGuard.Account.Infrastructure.Repositories;

public abstract class Repository<T>(IConfiguration configuration, string connectionName) : IRepository<T> where T : class, IEntity, new()
{
    private readonly string _connectionString = configuration.GetConnectionString(connectionName) ?? string.Empty;

    public int Execute(string command, object? parameters = null)
    {
        try
        {
            using var connection = new NpgsqlConnection(_connectionString);
            return connection.Execute(command, parameters);
        }
        catch (Exception)
        {
            throw;
        }
    }

    public async Task<int> ExecuteAsync(string command, object? parameters = null)
    {
        try
        {
            using var connection = new NpgsqlConnection(_connectionString);
            return await connection.ExecuteAsync(command, parameters);
        }
        catch (Exception)
        {
            throw;
        }
    }

    public R? ExecuteScalar<R>(string command, object? parameters = null)
    {
        try
        {
            using var connection = new NpgsqlConnection(_connectionString);
            return connection.ExecuteScalar<R>(command, parameters);
        }
        catch (Exception)
        {
            throw;
        }
    }

    public async Task<R?> ExecuteScalarAsync<R>(string command, object? parameters = null)
    {
        try
        {
            using var connection = new NpgsqlConnection(_connectionString);
            var value = await connection.ExecuteScalarAsync<R>(command, parameters);
            return value;
        }
        catch (Exception)
        {
            throw;
        }
    }

    public IEnumerable<T>? Query(string query, object? parameters = null)
    {
        try
        {
            using var connection = new NpgsqlConnection(_connectionString);
            return connection.Query<T>(query, parameters);
        }
        catch (Exception)
        {
            throw;
        }
    }

    public async Task<IEnumerable<T>?> QueryAsync(string query, object? parameters = null)
    {
        try
        {
            using var connection = new NpgsqlConnection(_connectionString);
            return await connection.QueryAsync<T>(query, parameters);
        }
        catch (Exception)
        {
            throw;
        }
    }

    public T? QueryFirstOrDefault(string query, object? parameters = null)
    {
        try
        {
            using var connection = new NpgsqlConnection(_connectionString);
            return connection.QueryFirstOrDefault<T>(query, parameters);
        }
        catch (Exception)
        {
            throw;
        }
    }

    public async Task<T?> QueryFirstOrDefaultAsync(string query, object? parameters = null)
    {
        try
        {
            using var connection = new NpgsqlConnection(_connectionString);
            return await connection.QueryFirstOrDefaultAsync<T>(query, parameters);
        }
        catch (Exception)
        {
            throw;
        }
    }
}