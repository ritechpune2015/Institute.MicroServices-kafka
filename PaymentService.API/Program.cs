using Microsoft.EntityFrameworkCore;
using PaymentService.Application.Services;
using PaymentService.Domain.Interfaces;
using PaymentService.Infrastructure.Context;
using PaymentService.Infrastructure.Messaging;
using PaymentService.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();

builder.Services.AddScoped<PaymentServices>();
builder.Services.AddDbContext<PaymentContext>(opt => opt.UseSqlServer(builder.Configuration.GetConnectionString("scon")));
builder.Services.AddSingleton<EnrollmentConsumer>();
var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();

var consumer = app.Services.GetRequiredService<EnrollmentConsumer>();
consumer.Start();

app.Run();
