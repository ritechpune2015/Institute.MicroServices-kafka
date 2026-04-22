
using EnrollmentMicroServices.Application.Dtos;
using EnrollmentMicroServices.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace EnrollmentServices.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnrollmentAPIController : ControllerBase
    {
        EnrollmentService _service;
        public EnrollmentAPIController(EnrollmentService csvr)
        {
            this._service = csvr;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCourses()
        {
            var res = await this._service.GetAllEnrollments();
            if (res == null || res.Count == 0)
                return NotFound("No Enrollments Found");

            return Ok(res);
        }


        [HttpPost]
        public async Task<IActionResult> AddCourse(EnrollmentCreateDto rec)
        {
            var res = await this._service.AddEnrollment(rec);
            return Ok(res);
        }
    }
}
