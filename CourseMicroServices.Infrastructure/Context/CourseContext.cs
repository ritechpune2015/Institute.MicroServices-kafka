using CourseMicroServices.Domain.Entities;
using Microsoft.EntityFrameworkCore;


namespace CourseMicroServices.Infrastructure.Context
{
    public class CourseContext:DbContext
    {
        public CourseContext(DbContextOptions<CourseContext> options) : base(options)
        {
        }
        public DbSet<Course> Courses { get; set; }
    }
}
