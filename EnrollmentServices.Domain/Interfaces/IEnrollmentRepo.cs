using EnrollmentServices.Domain.Entities;

namespace EnrollmentMicroServices.Domain.Interfaces
{
    public interface IEnrollmentRepo
    {
      Task<ICollection<Enrollment>> GetAll();
      Task<Enrollment> GetByID(Int64 id);
      Task<Enrollment> Add(Enrollment enrollment);
           
    }
}
