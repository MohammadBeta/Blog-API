using Blog.Domain.Entities.Common;
using Blog.Domain.Interfaces.Common;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blog.Infrastructure.Persistence.Repository
{
    public class BaseRepository<T> : IBaseRepostiry<T> where T : BaseEntity
    {
        private readonly BlogDbContext context;
        private readonly DbSet<T> dbSet;

        public BaseRepository(BlogDbContext context)
        {
            this.context = context;
            this.dbSet = context.Set<T>();
        }


        public async Task AddAsync(T entity)
        {
            await dbSet.AddAsync(entity);
        }

        public void Delete(T entity)
        {
            dbSet.Remove(entity);
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await dbSet.ToListAsync();
        }

        public async Task<T?> GetByIdAsync(Guid id)
        {
            return await dbSet.FirstOrDefaultAsync(entity => entity.Id == id);
        }

        public  IQueryable<T> Query()
        {
            return dbSet.AsQueryable();
        }

        public void Update(T entity)
        {
            dbSet.Update(entity);
        }
    }
}
