
using AutoMapper;
using Azure.Storage.Blobs.Models;
using Dotnethub_DataAccessLayer.Entities.ValueObjects;
using Dotnethub_DataAccessLayer.Enums;

namespace Dotnethub_BussinessLayer.Services
{
    public class CourseService(IUnitOfWork _uow, IImageService imageService, IMapper _mapper) : ICourseService
    {
        public async Task AddArticleContent(ArticleContentDto articleContent)
        {
            Article article = new Article();

            article.ArticleId = articleContent.ArticleId;

            if(articleContent.Blocktype == BlockCategory.Image)
            {
                var result = await imageService.UploadPhotoAsync(articleContent.Image);

                article.Articlebody.Add(new ArticleBody()
                {
                    Blocktype = articleContent.Blocktype,
                    Text = result.SecureUrl.AbsoluteUri
                });
            }
            else
            {
                article.Articlebody.Add(new ArticleBody()
                {
                    Blocktype = articleContent.Blocktype,
                    Text = articleContent.Text
                });
            }

            await _uow.Course.AddArticle(article);        }

        public async Task AddCourse(CourseDto course)
        {
            ArgumentNullException.ThrowIfNull(course);

            Courses newCourse = new Courses()
            {
                CourseId = Guid.NewGuid(),
                CourseHeader = course.CourseHeader,
                CourseDescription = course.CourseDescription,
                Tags = course.Tags,
                Releasedate = DateTime.UtcNow
            };

            await _uow.Course.Insert(newCourse);

            CourseContent newContent = new CourseContent()
            {
                CourseId = newCourse.CourseId,
                CourseHeader = course.CourseHeader,
                CourseDescription = course.CourseDescription,
                Sections = []
            };

            await _uow.Course.AddCourseSection(newContent);
        }

        public async Task AddCourseSection(CourseSectionDto section)
        {
            ArgumentNullException.ThrowIfNull(section);

            CourseContent course = new CourseContent()
            {
                CourseId = section.CourseId,
                CourseHeader = section.CourseHeader,
                CourseDescription = section.CourseDescription,
                Sections = section.Sections.Select(x => new Section()
                {
                    SectionId = Guid.NewGuid(),
                    Title = x.Title,
                    Contents = []
                }).ToList()
            };

            await _uow.Course.AddCourseSection(course);
        }

        public async Task AddSectionContent(SectionContentDto content)
        {
            SectionContent section = new SectionContent()
            {
                SectionId = content.SectionId,
                CourseId = content.CourseId,
                Topic = content.Topic,
                TopicDescription = content.TopicDescription,
            };

            await _uow.Course.AddSectionContent(section);
        }

        public async Task<IEnumerable<CourseDto>> GetAllCourses()
        {
            var courses = new List<CourseDto>();

            var courseList = await _uow.Course.GetAll();

            foreach (var course in courseList)
            {
                courses.Add(new CourseDto()
                {
                    CourseId = course.CourseId,
                    CourseHeader = course.CourseHeader,
                    CourseDescription = course.CourseDescription,
                    Releasedate = course.Releasedate,
                    Tags = course.Tags,
                });
            }

            return courses;
        }

        public async Task<FullArticleDto> GetArticleById(Guid articleId)
        {

            var article = await _uow.Course.GetArticalById(articleId);

            return new FullArticleDto()
            {
                ArticleId = article.ArticleId,
                ArticleHeader = article.ArticleHeader,
                ArticleDescription = article.ArticleDescription,
                ArticleBody = article.Articlebody
            };
        }

        public async Task<CourseContentDto> GetCourseContentById(Guid courseId)
        {
            var content = await _uow.Course.GetCourseContent(courseId);

            return _mapper.Map<CourseContentDto>(content);
        }

        public async Task<IEnumerable<CourseDto>> GetLatestCourses()
        {
            var courses = new List<CourseDto>();

            var courseList = await _uow.Course.GetLatestCourses();

            foreach (var course in courseList)
            {
                courses.Add(new CourseDto()
                {
                    CourseId = course.CourseId,
                    CourseHeader = course.CourseHeader,
                    CourseDescription = course.CourseDescription,
                    Releasedate = course.Releasedate,
                    Tags = course.Tags,
                });
            }

            return courses;
        }
    }
}
