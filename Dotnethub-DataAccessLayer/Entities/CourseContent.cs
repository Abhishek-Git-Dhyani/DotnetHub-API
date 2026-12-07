namespace Dotnethub_DataAccessLayer.Entities
{
    public class CourseContent
    {
        [BsonId]
        [BsonGuidRepresentation(GuidRepresentation.Standard)]
        public Guid CourseId { get; set; } = Guid.NewGuid();
        public string CourseHeader { get; set; }
        public string CourseDescription { get; set; }
        public ICollection<Section> Sections { get; set; }
    }
}
