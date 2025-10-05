using Domain.Models;
using System.Linq.Expressions;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories
{
    public abstract class RepositoryBase<T> : IRepositoryBase<T> where T : class
    {
        protected HistoryContext RepositoryContext { get; set; }

        public RepositoryBase(HistoryContext repositoryContext)
        {
            RepositoryContext = repositoryContext;
        }

        public async Task<List<T>> FindAll() =>
            await RepositoryContext.Set<T>().AsNoTracking().ToListAsync();

        public async Task<List<T>> FindByCondition(Expression<Func<T, bool>> expression) =>
            await RepositoryContext.Set<T>().Where(expression).AsNoTracking().ToListAsync();

        public async Task Create(T entity) =>
            await RepositoryContext.Set<T>().AddAsync(entity);

        public Task Update(T entity)
        {
            RepositoryContext.Set<T>().Update(entity);
            return Task.CompletedTask;
        }

        public Task Delete(T entity)
        {
            RepositoryContext.Set<T>().Remove(entity);
            return Task.CompletedTask;
        }
    }
}