namespace Dotnethub_BussinessLayer.DTOs
{
    public class CourseSectionDto
    {
        public Guid CourseId { get; set; }
        public string CourseHeader { get; set; }
        public string CourseDescription { get; set; }

        public Sections[] Sections { get; set; }
    }
    public class Sections
    {
        public Guid SectionId { get; set; }
        public string Title { get; set; }
        public ContentDto[] Contents { get; set; }
    }
}
