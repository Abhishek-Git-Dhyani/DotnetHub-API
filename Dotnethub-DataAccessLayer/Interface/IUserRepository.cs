namespace Dotnethub_DataAccessLayer.Interface
{
    public interface IUserRepository : IGenericRepository<Users>
    {
        Task<Users> GetUserByName(string name);
    }
}
