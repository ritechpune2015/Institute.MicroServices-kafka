using StudentSerices.Application.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentSerices.Application.Services
{
    public interface IStudentService
    {
        Task<StudentDto> GetStudentByID(Int64 id);
        Task<ICollection<StudentDto>> GetAllStudents();
        Task<StudentDto> AddStudent(StudentCreateDto student);
        
    }
}
