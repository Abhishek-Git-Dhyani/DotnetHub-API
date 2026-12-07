namespace Dotnethub_BussinessLayer.DTOs
{
    public class CourseDto
    {
        public Guid? CourseId { get; set; }
        public string CourseHeader { get; set; }
        public string CourseDescription { get; set; }
        public string[] Tags { get; set; }
        public DateTime Releasedate { get; set; }
    }
}
