using CourseMicroServices.Domain.Entities;

namespace CourseMicroServices.Application.Interfaces
{
    public interface ICourseRepo
    {
        Task<Course> Add(Course course);
        Task<ICollection<Course>> GetAll(); 
        Task<Course> GetByID(Int64 id);
    }
}
