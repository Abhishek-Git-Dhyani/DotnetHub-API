namespace Dotnethub_DataAccessLayer.Interface
{
    public interface IBlogRepository : IGenericRepository<Blogs>
    {
        Task<IEnumerable<Blogs>> GetLatestBlogs();
    }
}
