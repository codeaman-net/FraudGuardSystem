using System.Linq.Expressions;
using FraudGuard.Risk.Domain.Entities;

namespace FraudGuard.Risk.Domain.Repositories;

public interface IRepository<T> where T: class, IEntity, new()
{
    Task CreateAsync(T entity);
    Task<T> GetAsync(Expression<Func<T, bool>> expression);
    Task<IEnumerable<T>> ListAsync(Expression<Func<T, bool>> expression);
    Task UpdateAsync(T entity, Expression<Func<T, bool>> expression);
}