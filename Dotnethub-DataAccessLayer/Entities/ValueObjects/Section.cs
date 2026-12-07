namespace Dotnethub_DataAccessLayer.Entities.ValueObjects
{
    public class Section
    {
        [BsonId]
        [BsonGuidRepresentation(GuidRepresentation.Standard)]
        public Guid SectionId { get; set; }
        public string? Title { get; set; }
        public ICollection<Content> Contents { get; set; }
    }
}
