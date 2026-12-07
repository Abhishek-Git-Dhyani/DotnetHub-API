namespace Dotnethub_DataAccessLayer.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        public IUserRepository User { get; }
        public ICourseRepository Course { get; }
        public IBlogRepository Blogs { get; }
        public IBlogContentRepository BlogContent { get; }
        public UnitOfWork(MongoDbContext context)
        {
            User = new UserRepository(context);
            Course = new CourseRepository(context);
            Blogs = new BlogRepository(context);
            BlogContent = new BlogContentRepository(context);
        }
    }
}
