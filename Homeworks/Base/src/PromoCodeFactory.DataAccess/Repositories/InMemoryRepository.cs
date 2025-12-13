using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using PromoCodeFactory.Core.Abstractions.Repositories;
using PromoCodeFactory.Core.Domain;
namespace PromoCodeFactory.DataAccess.Repositories
{
    public class InMemoryRepository<T> : IRepository<T> where T : BaseEntity
    {
        protected IEnumerable<T> Data { get; set; }

        public InMemoryRepository(IEnumerable<T> data)
        {
            Data = data;
        }

        public Task<IEnumerable<T>> GetAllAsync()
        {
            return Task.FromResult(Data);
        }

        public Task<T> GetByIdAsync(Guid id)
        {                        
            return Task.FromResult(Data.FirstOrDefault(x => x.Id == id));
        }

        public Task<bool> AddAsync(T item)
        {
            Data = Data.Concat(new[] { item} );
            return Task.FromResult(true);
        }

        public Task<bool> RemoveByIdAsync(Guid id)
        {
            var entity = Data.FirstOrDefault(x => x.Id == id);
            if (entity == default)
                return Task.FromResult(false);

            Data = Data.Where(x => x.Id != id).ToList();
            
            return Task.FromResult(true);
        }

        public Task<bool> UpdateAsync(T newEntity)
        {
            var entity = Data.FirstOrDefault(x => x.Id == newEntity.Id);
            if (entity == default)
                return Task.FromResult(false);
            entity = newEntity;
            
            return Task.FromResult(true);
        }
    }
}