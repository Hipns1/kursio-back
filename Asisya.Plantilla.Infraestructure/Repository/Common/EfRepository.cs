using Asisya.Plantilla.Infraestructure.Interfaces.Common;
using Asisya.Plantilla.Infraestructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Asisya.Plantilla.Infraestructure.Repository.Common
{
    public class EfRepository<T> : IAsyncRepository<T> where T : class
    {
        protected readonly ApplicationDbContext _dbContext;
        public EfRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<T> AddAsync(T entity)
        {
            _dbContext.Set<T>().Add(entity);
            return entity;
        }

        public async Task UpdateAsync(T entity)
        {
            _dbContext.Entry(entity).State = EntityState.Modified;
        }

        public async Task DeleteAsync(T entity)
        {
            _dbContext.Set<T>().Remove(entity);
        }
    }
}
