namespace Dotnethub_DataAccessLayer.Entities
{
    public class Blogs
    {
        [BsonId]
        [BsonGuidRepresentation(GuidRepresentation.Standard)]
        public Guid BlogId { get; set; } = Guid.NewGuid();
        public string? ImageUri { get; set; }
        public string BlogHeader { get; set; }
        public string BlogDescription { get; set; }
        public DateTime ReleaseDate { get; set; }
        public string Tech { get; set; }
    }
}
