using EnrollmentServices.Domain.Entities;
using Microsoft.EntityFrameworkCore;


namespace EnrollmentServices.Infrastructure.Context
{
    public class EnrollmentContext:DbContext
    {
        public EnrollmentContext(DbContextOptions<EnrollmentContext> options) : base(options)
        {
        }
        public DbSet<Enrollment> Enrollments { get; set; }

    }
}
