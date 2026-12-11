using E_Commerce.Domain.Common;
using System.Linq.Expressions;

namespace E_Commerce.Domain.Interfaces;

public interface IGenericRepository<T> where T : BaseEntity
{
    Task<T?> GetByIdAsync(int id);

    Task<IReadOnlyList<T>> GetAllAsync();

    Task<IReadOnlyList<T>> GetAllWithIncludeAsync(params Expression<Func<T, object>>[] includes);

    void Add(T entity);

    void Update(T entity);

    void Delete(T entity);
}
