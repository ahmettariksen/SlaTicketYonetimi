using DestekCozum.API.Model;

namespace DestekCozum.API.API.DataAccessLayer.GenericRepository
{
    public interface IGenericRepository<T> where T : BaseModel
    {
        Task CreateAsync(T entity);
        IQueryable<T> GetAll();
        Task<T?> GetByIdAsync(int id);
        void Delete(T entity);
        void Update(T entity);
    }
}
