using Dotnethub_DataAccessLayer.Entities.ValueObjects;
using Dotnethub_DataAccessLayer.Enums;

namespace Dotnethub_BussinessLayer.Services
{
    public class BlogService(IUnitOfWork _uow, IImageService imageService) : IBlogService
    {
        public async Task AddBlog(AddBlogDto blog)
        {
            var image = await imageService.UploadPhotoAsync(blog.ImageUri);

            Blogs blogDescription = new Blogs()
            {
                BlogId = Guid.NewGuid(),
                BlogHeader = blog.BlogHeader,
                BlogDescription = blog.BlogDescription,
                ImageUri = image.SecureUrl.AbsoluteUri,
                ReleaseDate = DateTime.UtcNow,
                Tech = blog.Tech
            };

            await _uow.Blogs.Insert(blogDescription);

            BlogContent content = new BlogContent
            {
                BlogId = blogDescription.BlogId,
                ContentBody = []
            };

            await _uow.BlogContent.Insert(content);
        }
        public async Task AddBlogContent(BlogContentDto content)
        {
            BlogContent blog = new BlogContent();

            blog.BlogId = content.BlogId;

            if (content.Blocktype == BlockCategory.Image)
            {
                var result = await imageService.UploadPhotoAsync(content.Image);

                blog.ContentBody.Add(new BlogBody()
                {
                    Blocktype = content.Blocktype,
                    Text = result.SecureUrl.AbsoluteUri,
                });
            }
            else
            {
                blog.ContentBody.Add(new BlogBody()
                {
                    Blocktype = content.Blocktype,
                    Text = content.Text,
                });
            }

            var existing = await _uow.BlogContent.GetbyId(blog.BlogId);

            if (existing is null)
            {
                await _uow.BlogContent.Insert(blog);
            }
            else
            {
                existing.ContentBody = existing.ContentBody
                    .Concat(blog.ContentBody).ToList();

                await _uow.BlogContent.Update(existing.BlogId, existing);
            }
        }

        public async Task<IEnumerable<BlogDto>> GetAllBlogs()
        {
            List<BlogDto> blogList = new List<BlogDto>();

            var blogs = await _uow.Blogs.GetAll();

            foreach(var blog in blogs)
            {
                blogList.Add(new BlogDto()
                {
                    BlogId = blog.BlogId,
                    BlogHeader = blog.BlogHeader,
                    BlogDescription = blog.BlogDescription,
                    ImageUri = blog.ImageUri,
                    Tech= blog.Tech,
                    ReleaseDate = blog.ReleaseDate
                });
            }

            return blogList;
        }

        public async Task<FullBlogDto> GetBlogContent(Guid Id)
        {
            var blog = await _uow.Blogs.GetbyId(Id);
            var content = await _uow.BlogContent.GetbyId(Id);

            return new FullBlogDto()
            {
                BlogId = blog.BlogId,
                BlogHeader = blog.BlogHeader,
                BlogDescription = blog.BlogDescription,
                ImageUri = blog.ImageUri,
                Tech = blog.Tech,
                ReleaseDate = blog.ReleaseDate,
                ContentBody = content.ContentBody
            };
        }

        public async Task<IEnumerable<BlogDto>> GetLatestBlogs()
        {
            List<BlogDto> blogList = new List<BlogDto>();

            var blogs = await _uow.Blogs.GetLatestBlogs();

            foreach (var blog in blogs)
            {
                blogList.Add(new BlogDto()
                {
                    BlogId = blog.BlogId,
                    BlogHeader = blog.BlogHeader,
                    BlogDescription = blog.BlogDescription,
                    ImageUri = blog.ImageUri,
                    Tech = blog.Tech,
                    ReleaseDate = blog.ReleaseDate
                });
            }

            return blogList;
        }

        public Task UpdateBlog(BlogContentDto blog)
        {
            throw new NotImplementedException();
        }
    }
}

