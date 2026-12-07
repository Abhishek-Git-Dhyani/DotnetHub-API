namespace Dotnethub_DataAccessLayer.Entities
{
    public class BlogContent
    {
        [BsonId]
        [BsonGuidRepresentation(GuidRepresentation.Standard)]
        public Guid BlogId { get; set; }
        public ICollection<BlogBody> ContentBody { get; set; } = new List<BlogBody>();
    }
}
