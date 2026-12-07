namespace Dotnethub_DataAccessLayer.Entities.ValueObjects
{
    public class Content
    {
        [BsonId]
        [BsonGuidRepresentation(GuidRepresentation.Standard)]
        public Guid TopicId { get; set; } = Guid.NewGuid();
        public string Topic { get; set; }
        public string TopicDescription { get; set; }
    }
}
