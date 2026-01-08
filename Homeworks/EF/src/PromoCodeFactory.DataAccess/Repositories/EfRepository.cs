using Microsoft.EntityFrameworkCore;
using PromoCodeFactory.Core.Abstractions.Repositories;
using PromoCodeFactory.Core.Domain;
using PromoCodeFactory.DataAccess.Data;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PromoCodeFactory.DataAccess.Repositories
{
    public class EfRepository<T>
        : IEfRepository<T>
        where T : BaseEntity
    {

        private readonly ApplicationDbContext _dataContext;

        public ApplicationDbContext DateContext { 
            get { return _dataContext; }
        }

        public EfRepository(ApplicationDbContext context)
        {
            _dataContext = context;
        }

        public async Task<T> AddAsync(T entity)
        {
            await _dataContext.Set<T>().AddAsync(entity);
            await _dataContext.SaveChangesAsync();
            return entity;
        }

        public async Task DeleteAsync(Guid id)
        {
            var record = _dataContext.Set<T>().FirstOrDefault<T>(x => x.Id == id);
            if (record != null)
            {
                _dataContext.Set<T>().Remove(record);
                await _dataContext.SaveChangesAsync();
            }
        }


        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _dataContext.Set<T>().ToListAsync();
        }
        public async Task<IEnumerable<T>> GetAllAsync(Func<IQueryable<T>, IQueryable<T>> includeFunc)
        {
            IQueryable<T> query = _dataContext.Set<T>();
            query = includeFunc(query);
            return await query.ToListAsync() as IEnumerable<T>;
        }
        
        public async Task<T> GetByIdAsync(Guid id)
        {
            return await _dataContext.Set<T>().FirstOrDefaultAsync<T>(x => x.Id == id);
        }

        public async Task<T> GetByIdAsync(Guid id, Func<IQueryable<T>, IQueryable<T>> includeFunc)
        {
            IQueryable<T> query = _dataContext.Set<T>();
            query = includeFunc(query);
            return await query.FirstOrDefaultAsync(x => x.Id == id) as T;

            //throw new NotImplementedException();
        }



        //public async Task<T> GetByIdAsync<TInclude>(Guid id, Func<IQueryable<TInclude>, IQueryable<TInclude>> includeFunc)
        //    where TInclude : BaseEntity
        //{
        //    IQueryable<TInclude> query = _dataContext.Set<TInclude>();

        //    // Применяем Include через переданный делегат
        //    query = includeFunc(query);

        //    return await query.FirstOrDefaultAsync(x => x.Id == id) as T;
        //}

        public async Task UpdateAsync(T entity)
        {
            //throw new NotImplementedException();
            var updatedEntity  = _dataContext.Set<T>().Update(entity);
            await _dataContext.SaveChangesAsync();
        }

        
    }
}
