
using AutoMapper;
using Dotnethub_DataAccessLayer.Entities.ValueObjects;

namespace Dotnethub_BussinessLayer.Services
{
    public class CourseService(IUnitOfWork _uow, IImageService imageService, IMapper _mapper) : ICourseService
    {
        public Task AddArticle(ArticleDto article)
        {
            throw new NotImplementedException();
        }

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

        public Task<Article> GetArticleById(Guid articleId)
        {
            throw new NotImplementedException();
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
