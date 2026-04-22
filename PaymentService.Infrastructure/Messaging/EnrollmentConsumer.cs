using BuildingBlocks.Events.Events;
using Confluent.Kafka;
using Microsoft.Extensions.DependencyInjection;
using PaymentService.Domain.Entities;
using PaymentService.Domain.Interfaces;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace PaymentService.Infrastructure.Messaging
{
    public class EnrollmentConsumer
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public EnrollmentConsumer(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        public void Start()
        {
            var config = new ConsumerConfig
            {
                BootstrapServers = "localhost:9092",
                GroupId = "payment-group",
                AutoOffsetReset = AutoOffsetReset.Earliest
            };

            using var consumer = new ConsumerBuilder<Ignore, string>(config).Build();

            consumer.Subscribe("enrollment-topic");

            using var scope = _scopeFactory.CreateScope();
            var repo = scope.ServiceProvider.GetRequiredService<IPaymentRepository>();

            while (true)
            {
               // var result = consumer.Consume();
                
                var result = consumer.Consume(TimeSpan.FromSeconds(5));

                if (result == null) continue;

                _ = Task.Run(async () =>
                {
                    try
                    {
                        var body = result.Message.Value;

                        var eventData = JsonSerializer.Deserialize<EnrollmentCreatedEvent>(result.Message.Value);

                        using var scope = _scopeFactory.CreateScope();
                        var repo = scope.ServiceProvider.GetRequiredService<IPaymentRepository>();

                        var payment = new Payment
                        {
                            StudentID = eventData.StudentID,
                            CourseID = eventData.CourseID,
                            Amount = eventData.Amount,
                            PaymentDate = DateTime.UtcNow,
                            Status = eventData.Status
                        };

                        await repo.AddAsync(payment);

                        Console.WriteLine($"Payment Created: {payment.PaymentID}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error: {ex.Message}");
                    }
                });
            }

           
        }


    }
}
