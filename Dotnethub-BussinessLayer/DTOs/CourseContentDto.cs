using Dotnethub_DataAccessLayer.Entities.ValueObjects;

namespace Dotnethub_BussinessLayer.DTOs
{
    public class CourseContentDto
    {
        public Guid CourseId { get; set; }
        public string CourseHeader { get; set; }
        public string CourseDescription { get; set; }
        public ICollection<Section> Sections { get; set; }
    }
    public class ContentDto
    {
        public string Topic { get; set; }
        public string TopicDescription { get; set; }
    }
}
