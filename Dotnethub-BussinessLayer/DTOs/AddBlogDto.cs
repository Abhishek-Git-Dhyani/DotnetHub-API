using Microsoft.AspNetCore.Http;

namespace Dotnethub_BussinessLayer.DTOs
{
    public class AddBlogDto
    {
        public Guid BlogId { get; set; }
        public IFormFile ImageUri { get; set; }
        public string BlogHeader { get; set; }
        public string BlogDescription { get; set; }
        public DateTime ReleaseDate { get; set; }
        public string? Tech { get; set; }
    }
}
