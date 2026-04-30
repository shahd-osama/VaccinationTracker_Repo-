using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using VaccinationTracker.DAL.Data;
using VaccinationTracker.DAL.Repositories.Interfaces;

namespace VaccinationTracker.DAL.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly AppDbContext _ctx;
        protected readonly DbSet<T> _set;

        public GenericRepository(AppDbContext ctx)
        {
            _ctx = ctx;
            _set = ctx.Set<T>();
        }

        public async Task<IEnumerable<T>> GetAllAsync()
            => await _set.ToListAsync();

        public async Task<T?> GetByIdAsync(int id)
            => await _set.FindAsync(id);

        public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
            => await _set.Where(predicate).ToListAsync();

        public async Task AddAsync(T entity)
            => await _set.AddAsync(entity);

        public void Update(T entity)
            => _set.Update(entity);

        public void Delete(T entity)
            => _set.Remove(entity);
    }
}