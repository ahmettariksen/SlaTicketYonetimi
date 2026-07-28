using DestekCozum.API.API.DataAccessLayer.Context;
using DestekCozum.API.API.DataAccessLayer.GenericRepository;
using DestekCozum.API.Model;
using System.Collections;

namespace DestekCozum.API.API.DataAccessLayer.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDestekDB context;
        private Hashtable? repositories;

        public UnitOfWork(AppDestekDB _context)
        {
            context = _context ?? throw new ArgumentNullException(nameof(_context));
        }

        public void Dispose()
        {
            context.Dispose();
        }

        public IGenericRepository<T> Repository<T>() where T : BaseModel
        {
            if (repositories == null)
                repositories = new Hashtable();

            var type = typeof(T).Name;
            if (!repositories.ContainsKey(type))
            {
                var repositoryType = typeof(EFGenericRepository<>);
                var repositoryInstance = Activator.CreateInstance(repositoryType.MakeGenericType(typeof(T)), context);
                repositories.Add(type, repositoryInstance);
            }
            return (IGenericRepository<T>)repositories[type]!;
        }

        public async Task<int> SaveChangesAsync()
        {
            return await context.SaveChangesAsync();
        }
    }
}
