namespace Dotnethub_BussinessLayer.Interfaces
{
    public interface IBlogService
    {
        Task<IEnumerable<BlogDto>> GetAllBlogs();
        Task<IEnumerable<BlogDto>> GetLatestBlogs();
        Task<FullBlogDto> GetBlogContent(Guid Id);
        Task AddBlog(AddBlogDto blog);
        Task AddBlogContent(BlogContentDto blog);
        Task UpdateBlog(BlogContentDto blog);
    }
}
