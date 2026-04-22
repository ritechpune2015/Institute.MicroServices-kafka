using StudentServices.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentServices.Domain.Interfaces
{
    public interface IStudentRepo
    {
        Task<ICollection<Student>> GetAll();
        Task<Student> GetByID(Int64 id);
        Task<Student> Add(Student student);
        Task<Student> Update(Student student);
        Task<bool> Delete(Int64 id);

    }
}
