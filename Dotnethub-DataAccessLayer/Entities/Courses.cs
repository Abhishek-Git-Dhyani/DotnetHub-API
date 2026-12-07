namespace Dotnethub_DataAccessLayer.Entities
{
    public class Courses
    {
        [BsonId]
        [BsonGuidRepresentation(GuidRepresentation.Standard)]
        public Guid CourseId { get; set; } = Guid.NewGuid();
        public string CourseHeader { get; set; }
        public string CourseDescription { get; set; }
        public string[] Tags { get; set; }
        public DateTime Releasedate { get; set; }
    }
}
