using DestekCozum.API.API.DataAccessLayer.Context;
using DestekCozum.API.Model;
using Microsoft.EntityFrameworkCore;

namespace DestekCozum.API.API.DataAccessLayer.GenericRepository
{
    public class EFGenericRepository<T> : IGenericRepository<T> where T : BaseModel
    {
        private readonly AppDestekDB context;
        private readonly DbSet<T> dbSet;

        public EFGenericRepository(AppDestekDB _context)
        {
            context = _context;
            dbSet = context.Set<T>();
        }

        public async Task CreateAsync(T entity)
        {
            entity.CreatedAt = DateTime.UtcNow;
            await dbSet.AddAsync(entity);
        }
        public void Delete(T entity)
        {
            entity.IsDeleted = true;
            entity.UpdatedAt = DateTime.UtcNow;

            dbSet.Update(entity);
        }

        public IQueryable<T> GetAll()

          => dbSet.AsNoTracking();


        public async Task<T?> GetByIdAsync(int id)

          => await dbSet.FirstOrDefaultAsync(x => x.Id == id);


        public void Update(T entity)
        {
            entity.UpdatedAt = DateTime.UtcNow;
            dbSet.Update(entity);
        }
    }
}
