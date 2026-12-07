namespace Dotnethub_DataAccessLayer.Interface
{
    public interface IUnitOfWork
    {
        IUserRepository User { get; }
        ICourseRepository Course { get; }
        IBlogRepository Blogs { get; }
        IBlogContentRepository BlogContent { get; }
    }
}
