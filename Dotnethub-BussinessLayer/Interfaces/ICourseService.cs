namespace Dotnethub_BussinessLayer.Interfaces
{
    public interface ICourseService
    {
        Task<IEnumerable<CourseDto>> GetLatestCourses();
        Task<IEnumerable<CourseDto>> GetAllCourses();
        Task<CourseContentDto> GetCourseContentById(Guid courseId);
        Task<Article> GetArticleById(Guid articleId);
        Task AddCourse(CourseDto course);
        Task AddCourseSection(CourseSectionDto section);
        Task AddSectionContent(SectionContentDto content);
        Task AddArticle(ArticleDto article);
    }
}
