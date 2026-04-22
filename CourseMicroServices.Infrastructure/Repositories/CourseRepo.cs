using CourseMicroServices.Application.Interfaces;
using CourseMicroServices.Domain.Entities;
using CourseMicroServices.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;


namespace CourseMicroServices.Infrastructure.Repositories
{
    public class CourseRepo : ICourseRepo
    {
        private readonly CourseContext _context;
        public CourseRepo(CourseContext context)
        {
            this._context = context;
        }

        public async Task<Course> Add(Course course)
        {
            await this._context.Courses.AddAsync(course);
            await this._context.SaveChangesAsync();
            return course;
        }

        public async Task<ICollection<Course>> GetAll()
        {
            return await this._context.Courses.ToListAsync();
        }

        public async Task<Course> GetByID(long id)
        {
          return await this._context.Courses.FindAsync(id);
        }
    }
}
