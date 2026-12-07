namespace Dotnethub_BussinessLayer.DTOs
{
    public class SectionContentDto
    {
        public Guid CourseId { get; set; }
        public Guid SectionId { get; set; }
        public string Topic { get; set; }
        public string TopicDescription { get; set; }
    }
}
