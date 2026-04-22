using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentSerices.Application.Dtos;
using StudentSerices.Application.Services;

namespace StudentServices.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentAPIController : ControllerBase
    {
        IStudentService service;
        public StudentAPIController(IStudentService service)
        {
            this.service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllStudents()
        {
            var res = await this.service.GetAllStudents();
            return Ok(res);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByID(Int64 id)
        {
            var res = await this.service.GetStudentByID(id);
            if(res == null)
                return NotFound($"No Student Found with ID: {id}");
            return Ok(res);
        }

        [HttpPost]
        public async Task<IActionResult> AddStudent(StudentCreateDto student)
        {
            var res = await this.service.AddStudent(student);
            return Ok(res);
        }
    }
}
