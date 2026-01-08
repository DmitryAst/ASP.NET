using PromoCodeFactory.Core.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PromoCodeFactory.Core.Abstractions.Repositories
{
    public interface IRepository<T>
        where T : BaseEntity
    {
        Task<IEnumerable<T>> GetAllAsync();

        Task<T> GetByIdAsync(Guid id);

        //Task<T> GetByIdAsync(Guid id, Func<IQueryable<T>, IQueryable<T>> includeFunc);

        Task<T> AddAsync(T entity);

        Task DeleteAsync(Guid id);

        Task UpdateAsync(T entity);
    }
}