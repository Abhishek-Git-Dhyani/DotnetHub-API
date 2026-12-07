namespace Dotnethub_DataAccessLayer.Repositories
{
    public class BlogRepository : GenericRepository<Blogs>, IBlogRepository
    {
        private readonly IMongoCollection<Blogs> blogs;
        public BlogRepository(MongoDbContext context) : base(context, "Blog")
        {
            this.blogs = context.GetCollection<Blogs>("Blog");
        }
        public async Task<IEnumerable<Blogs>> GetLatestBlogs()
        {
            return await blogs.Find(_ => true)
                .SortByDescending(x => x.ReleaseDate)
                .Limit(3).ToListAsync();
        }
    }
}
