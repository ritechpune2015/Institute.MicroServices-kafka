
using EnrollmentMicroServices.Application.Services;
using EnrollmentMicroServices.Domain.Interfaces;
using EnrollmentServices.Application.Mappings;
using EnrollmentServices.Infrastructure.Context;
using EnrollmentServices.Infrastructure.Messaging;
using EnrollmentServices.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpClient();
builder.Services.AddAutoMapper(typeof(MappingProfile));
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<EnrollmentContext>(
    opt=>opt.UseSqlServer(builder.Configuration.GetConnectionString("scon"))
    );
builder.Services.AddScoped<EnrollmentService>();
builder.Services.AddScoped<IEnrollmentRepo, EnrollmentRepo>();
builder.Services.AddSingleton<EnrollmentPublisher>();

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.Run();
