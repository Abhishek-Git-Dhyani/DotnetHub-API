namespace Dotnethub_DataAccessLayer.Repositories
{
    public class BlogContentRepository : GenericRepository<BlogContent> , IBlogContentRepository
    {
        public BlogContentRepository(MongoDbContext context) : base(context, "BlogContent")
        {
            
        }
    }
}
