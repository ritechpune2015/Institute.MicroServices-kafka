using StudentSerices.Application.Dtos;
using StudentServices.Domain.Entities;
using StudentServices.Domain.Interfaces;


namespace StudentSerices.Application.Services
{
    public class StudentService : IStudentService
    {
        IStudentRepo repo;
        public StudentService(IStudentRepo repo)
        {
            this.repo = repo;
        }
        public async Task<StudentDto> AddStudent(StudentCreateDto student)
        {
            Student rec = new Student()
            {
                 Address= student.Address,
                 EmailID= student.EmailID,
                 MobileNo= student.MobileNo,
                 StudentName= student.StudentName
            };
            var res=await this.repo.Add(rec);
            var result= new StudentDto()
            {
                Address = res.Address,
                EmailID = res.EmailID,
                MobileNo = res.MobileNo,
                StudentID= res.StudentID,
                StudentName= res.StudentName
            };
            return  result;
        }

        public async Task<ICollection<StudentDto>> GetAllStudents()
        {
            var res=await this.repo.GetAll();
            var result = res.Select(x => new StudentDto()
            {
                Address = x.Address,
                EmailID = x.EmailID,
                MobileNo = x.MobileNo,
                StudentID = x.StudentID,
                StudentName = x.StudentName
            }).ToList();
            return result;
        }

        public async Task<StudentDto> GetStudentByID(long id)
        {
           var res=await this.repo.GetByID(id);
            if (res != null)
            {
                var result = new StudentDto()
                {
                    Address = res.Address,
                    EmailID = res.EmailID,
                    MobileNo = res.MobileNo,
                    StudentID = res.StudentID,
                    StudentName = res.StudentName
                };
                return result;
            }
            return null;
        }
    }
}
