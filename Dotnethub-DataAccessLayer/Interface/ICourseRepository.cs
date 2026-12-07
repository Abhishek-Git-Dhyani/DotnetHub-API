namespace Dotnethub_DataAccessLayer.Interface
{
    public interface ICourseRepository : IGenericRepository<Courses>
    {
        Task<IEnumerable<Courses>> GetLatestCourses();
        Task AddCourseSection(CourseContent content);
        Task AddSectionContent(SectionContent sectionContent);
        Task AddArticle(Article article);
        Task<Article> GetArticalById(Guid articleId);
        Task<CourseContent> GetCourseContent(Guid courseId);
        Task DeleteCourseContent(Guid contentId);
        Task DeleteArticle(Guid articleId);

    }
}
