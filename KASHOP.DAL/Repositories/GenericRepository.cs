using KASHOP.DAL.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using static System.Net.WebRequestMethods;

namespace KASHOP.DAL.Repositories
{
    public class GenericRepository <T> : IGenericRepository<T> where T : class
    {
        private readonly ApplicationDbContext _context;
        protected readonly DbSet<T> _dbSet;
public GenericRepository (ApplicationDbContext context)
        {
            _context = context;
           _dbSet = _context.Set<T>();
        }
        public async Task CreateAsync (T entity , CancellationToken cancellationToken = default)
        {
         await _dbSet.AddAsync(entity , cancellationToken);
        }
        public void Update(T entity)
        {
            _dbSet.Update(entity);
        }
        public void  Remove(T entity)
        {
            _dbSet.Remove(entity);
        }
        public async Task<List<T>> GetAsync(Expression<Func<T,bool>>? filter = null , List<Expression<Func<T, object>>>? includes = null  ,
            bool tracked= false , CancellationToken cancellationToken = default)
        {
            var query = BuildQuery(includes, tracked);

            if (filter is not null)
                query = query.Where(filter);
            
            return await query.ToListAsync(cancellationToken);
        }

        public async Task<T?> GetOneAsync(Expression<Func<T, bool>>? filter = null, List<Expression<Func<T, object>>>? includes = null,
            bool tracked = false, CancellationToken cancellationToken = default)
        {
            var query = BuildQuery(includes, tracked);

            return await query.FirstOrDefaultAsync(filter,cancellationToken);
        }


        private IQueryable<T> BuildQuery(List<Expression<Func<T, object>>>? includes = null, bool tracked = false)
        {
            IQueryable<T> query = _dbSet;
            if (!tracked)
                query = query.AsNoTracking();

            if (includes is not null)
            {
                foreach (var include in includes)
                {

                    query = query.Include(include);
                }
            }
            return query;
        }
    }

 
}

