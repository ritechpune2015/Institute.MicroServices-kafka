using Microsoft.EntityFrameworkCore;
using StudentServices.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentServices.Infrastructure.Context
{
    public class InstituteContext:DbContext
    {
        public InstituteContext(DbContextOptions<InstituteContext> options) : base(options)
        {
        }
        public DbSet<Student> Students { get; set; }
    }
}
