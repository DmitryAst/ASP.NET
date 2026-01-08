using PromoCodeFactory.Core.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PromoCodeFactory.Core.Abstractions.Repositories
{
    public interface IEfRepository<T>: IRepository<T> where T : BaseEntity
    {        
       public  Task<T> GetByIdAsync(Guid id, Func<IQueryable<T>, IQueryable<T>> includeFunc);

       public Task<IEnumerable<T>> GetAllAsync(Func<IQueryable<T>, IQueryable<T>> includeFunc);        
    }
}
