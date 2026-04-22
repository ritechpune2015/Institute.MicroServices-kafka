using Microsoft.EntityFrameworkCore;
using StudentServices.Domain.Entities;
using StudentServices.Domain.Interfaces;
using StudentServices.Infrastructure.Context;


namespace StudentServices.Infrastructure.Repositories
{
    public class StudentRepo : IStudentRepo
    {
        InstituteContext _context;
        public StudentRepo(InstituteContext context)
        {
            _context = context;
        }   
        public async Task<Student> Add(Student student)
        {
            await this._context.Students.AddAsync(student);
            await this._context.SaveChangesAsync();
            return student; 
        }

        public async Task<bool> Delete(long id)
        {
            var rec=await this._context.Students.FindAsync(id);
            if (rec != null)
            {
                this._context.Students.Remove(rec);
                await this._context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<ICollection<Student>> GetAll()
        {
            return await this._context.Students.ToListAsync();
        }

        public async Task<Student> GetByID(long id)
        {
            return await this._context.Students.FindAsync(id);
        }

        public async Task<Student> Update(Student student)
        {
            this._context.Students.Update(student);
            await this._context.SaveChangesAsync();
            return student;
        }
    }
}
