using EmailServices.Infrastructure.Messaging;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddSingleton<EnrollmentConsumer>();
var app = builder.Build();
var consumer = app.Services.GetRequiredService<EnrollmentConsumer>();
consumer.Start();

app.MapControllers();
app.Run();
