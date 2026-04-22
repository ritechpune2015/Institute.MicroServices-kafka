
using CourseMicroServices.Application.Interfaces;
using CourseMicroServices.Application.Mappings;
using CourseMicroServices.Application.Services;
using CourseMicroServices.Infrastructure.Context;
using CourseMicroServices.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddAutoMapper(typeof(MappingProfile));
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<CourseContext>(
    opt=>opt.UseSqlServer(builder.Configuration.GetConnectionString("scon"))
    );
builder.Services.AddScoped<CourseService>();
builder.Services.AddScoped<ICourseRepo, CourseRepo>();

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.Run();
