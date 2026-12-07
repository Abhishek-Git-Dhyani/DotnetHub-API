namespace Dotnethub_DataAccessLayer.Interface
{
    public interface IGenericRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAll();
        Task<T> GetbyId(Guid Id);
        Task Insert(T obj);
        Task Update(Guid Id,T obj);
        Task Delete(Guid id);
    }
}
