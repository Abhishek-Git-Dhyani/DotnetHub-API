using Dotnethub_DataAccessLayer.Entities.ValueObjects;

namespace Dotnethub_BussinessLayer.DTOs
{
    public class FullBlogDto
    {
        public Guid BlogId { get; set; }
        public string ImageUri { get; set; }
        public string BlogHeader { get; set; }
        public string BlogDescription { get; set; }
        public DateTime ReleaseDate { get; set; }
        public string? Tech { get; set; }
        public ICollection<BlogBody> ContentBody { get; set; } = new List<BlogBody>();
    }
}
