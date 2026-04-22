
using EnrollmentMicroServices.Domain.Interfaces;
using EnrollmentServices.Domain.Entities;
using EnrollmentServices.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace EnrollmentServices.Infrastructure.Repositories
{
    public class EnrollmentRepo : IEnrollmentRepo
    {
        EnrollmentContext _context;
        public EnrollmentRepo(EnrollmentContext context)
        {
            _context = context;
        }
        public async Task<Enrollment> Add(Enrollment enrollment)
        {
            await this._context.Enrollments.AddAsync(enrollment);
            await this._context.SaveChangesAsync();
            return enrollment;
        }

        public async Task<ICollection<Enrollment>> GetAll()
        {
            return await this._context.Enrollments.ToListAsync();
        }

        public  async Task<Enrollment> GetByID(long id)
        {
            return await this._context.Enrollments.FindAsync(id);
        }
    }
}
