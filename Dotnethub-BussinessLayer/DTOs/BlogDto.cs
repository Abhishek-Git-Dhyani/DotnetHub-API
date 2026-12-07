namespace Dotnethub_BussinessLayer.DTOs
{
    public class BlogDto
    {
        public Guid BlogId { get; set; }
        public string ImageUri { get; set; }
        public string BlogHeader { get; set; }
        public string BlogDescription { get; set; }
        public DateTime ReleaseDate { get; set; }
        public string? Tech { get; set; }
    }
}
