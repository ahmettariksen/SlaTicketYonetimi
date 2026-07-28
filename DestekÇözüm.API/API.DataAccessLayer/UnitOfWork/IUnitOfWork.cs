using DestekCozum.API.API.DataAccessLayer.GenericRepository;
using DestekCozum.API.Model;

namespace DestekCozum.API.API.DataAccessLayer.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        Task<int> SaveChangesAsync();
        IGenericRepository<T> Repository<T>() where T : BaseModel;
    }
}
