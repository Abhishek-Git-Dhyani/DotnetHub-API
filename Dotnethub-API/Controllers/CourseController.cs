using Dotnethub_BussinessLayer.DTOs;
using Dotnethub_BussinessLayer.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Dotnethub_API.Controllers
{
    public class CourseController : _BaseController
    {
        private readonly ICourseService courseService;
        public CourseController(ICourseService courseService)
        {
            this.courseService = courseService;
        }
        [HttpPost]
        public async Task AddNewCourse(CourseDto course)
        {
            await courseService.AddCourse(course);
        }
        [HttpPost]
        public async Task AddCourseSection(CourseSectionDto section)
        {
            await courseService.AddCourseSection(section);
        }
        [HttpPost]
        public async Task AddSectionContent(SectionContentDto sectionContent)
        {
            await courseService.AddSectionContent(sectionContent);
        }
        [HttpGet]
        public async Task<IEnumerable<CourseDto>> GetCourses()
        {
            var result = await courseService.GetAllCourses();
            return result;
        }
        [HttpGet]
        public async Task<IEnumerable<CourseDto>> GetLatestCourses()
        {
            var result = await courseService.GetLatestCourses();
            return result;
        }

        [HttpGet]
        public async Task<CourseContentDto> GetCourseContent(Guid Id)
        {
            var result = await courseService.GetCourseContentById(Id);
            return result;
        }
    }
}
