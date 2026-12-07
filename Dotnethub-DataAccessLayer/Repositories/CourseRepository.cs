using Dotnethub_DataAccessLayer.Entities;
using MongoDB.Driver;

namespace Dotnethub_DataAccessLayer.Repositories
{
    public class CourseRepository : GenericRepository<Courses> , ICourseRepository
    {
        private readonly IMongoCollection<Courses> _courses;
        private readonly IMongoCollection<CourseContent> _content;
        private readonly IMongoCollection<Article> _articles;
        public CourseRepository(MongoDbContext context) : base(context, "Courses")
        {
            _courses = context.GetCollection<Courses>("Courses");
            _content = context.GetCollection<CourseContent>("CourseContent");
            _articles = context.GetCollection<Article>("Article");
        }
        public async Task<IEnumerable<Courses>> GetLatestCourses()
        {
            return await _courses.Find(_ => true)
                .SortByDescending(x => x.Releasedate)
                .Limit(2).ToListAsync();
        }
        public async Task AddCourseSection(CourseContent content)
        {
            var existing = await _content
                .Find(x => x.CourseId == content.CourseId)
                .FirstOrDefaultAsync();

            if(existing is null)
            {
                await _content.InsertOneAsync(content);
                return;
            }

            existing.Sections = existing.Sections
                .Concat(content.Sections).ToList();

            await _content.ReplaceOneAsync(x => x.CourseId == content.CourseId, existing);
        }
        public async Task AddSectionContent(SectionContent content)
        {
            var course = await _content
                .Find(x => x.CourseId == content.CourseId)
                .FirstOrDefaultAsync();

            if (course is null) return;

            var section = course.Sections
                .FirstOrDefault(x => x.SectionId == content.SectionId);

            section.Contents ??= new List<Content>();

            var newContent = new Content()
            {
                TopicId = Guid.NewGuid(),
                Topic = content.Topic,
                TopicDescription = content.TopicDescription
            };

            section.Contents = section.Contents
                .Append(newContent).ToList();

            var result = await _content.ReplaceOneAsync(
                x => x.CourseId == content.CourseId, course);

            if(result.ModifiedCount > 0)
            {
                Article article = new Article()
                {
                    ArticleId = newContent.TopicId,
                    ArticleHeader = newContent.Topic,
                    ArticleDescription = newContent.TopicDescription,
                    Articlebody = []
                };

                await _articles.InsertOneAsync(article);
            }

        }
        public async Task AddArticle(Article article)
        {
            var existing = await _articles
                .Find(x => x.ArticleId == article.ArticleId)
                .FirstOrDefaultAsync();

            if (existing is null)
                await _articles.InsertOneAsync(article);

            existing.Articlebody = existing.Articlebody
                .Concat(article.Articlebody).ToArray();

            await _articles
                .ReplaceOneAsync(x => x.ArticleId == article.ArticleId, existing);

        }
        public async Task<Article> GetArticalById(Guid articleId)
        {
            return await _articles
                .Find(x => x.ArticleId == articleId)
                .FirstOrDefaultAsync();
        }
        public async Task<CourseContent> GetCourseContent(Guid courseId)
        {
            return await _content
                .Find(x => x.CourseId == courseId)
                .FirstOrDefaultAsync();
        }
        public async Task DeleteCourseContent(Guid contentId)
        {
            await _content.DeleteOneAsync(x => x.CourseId == contentId);
        }
        public async Task DeleteArticle(Guid articleId)
        {
            await _articles.DeleteOneAsync(x => x.ArticleId == articleId);
        }
    }
}
