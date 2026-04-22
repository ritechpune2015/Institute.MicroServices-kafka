using CourseMicroServices.Application.Dtos;
using CourseMicroServices.Application.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CourseMicroServices.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseAPIController : ControllerBase
    {
        CourseService _courseservice;
        public CourseAPIController(CourseService csvr)
        {
            this._courseservice = csvr;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCourses()
        {
            var res = await this._courseservice.GetAllCourses();
            if (res == null || res.Count == 0)
                return NotFound("No Courses Found");

            return Ok(res);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByID(Int64 id)
        {
            var rec = await this._courseservice.GetCourseByID(id);
            if (rec == null)
                return NotFound($"No Course Found with ID: {id}");

            return Ok(rec);
        }

        [HttpPost]
        public async Task<IActionResult> AddCourse(CourseCreateDto rec)
        {
            var res = await this._courseservice.AddCourse(rec);
            return Ok(res);
        }
    }
}
