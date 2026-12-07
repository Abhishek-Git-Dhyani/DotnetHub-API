namespace Dotnethub_DataAccessLayer.Entities.ValueObjects
{
    public class SectionContent
    {
        public Guid CourseId { get; set; }
        public Guid SectionId { get; set; }
        public string Topic { get; set; }
        public string TopicDescription { get; set; }
    }
}
