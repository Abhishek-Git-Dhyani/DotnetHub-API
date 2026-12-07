using Dotnethub_BussinessLayer.DTOs;
using Dotnethub_BussinessLayer.Interfaces;
using Dotnethub_DataAccessLayer.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Dotnethub_API.Controllers
{
    public class BlogsController : _BaseController
    {
        private readonly IBlogService blogService;
        public BlogsController(IBlogService blogService)
        {
            this.blogService = blogService;
        }
        [HttpGet]
        public async Task<IEnumerable<BlogDto>> GetLatestBlogs()
        {
            var result = await blogService.GetLatestBlogs();
            return result;
        }
        [HttpGet]
        public async Task<IEnumerable<BlogDto>> GetBlogs()
        {
            var result = await blogService.GetAllBlogs();
            return result;
        }
        [HttpPost]
        public async Task AddBlog(AddBlogDto blog)
        {
            await blogService.AddBlog(blog);
        }
        [HttpPost]
        public async Task AddBlogContent([FromForm] BlogContentDto content)
        {
            await blogService.AddBlogContent(content);
        }
        [HttpGet]
        public async Task<FullBlogDto> GetBlogById(Guid Id)
        {
            var result = await blogService.GetBlogContent(Id);
            return result;
        }
    }
}
