using BuildingBlocks.Events.Events;
using Confluent.Kafka;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json;

namespace EmailServices.Infrastructure.Messaging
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
                GroupId = "email-group",
                AutoOffsetReset = AutoOffsetReset.Earliest
            };

            using var consumer = new ConsumerBuilder<Ignore, string>(config).Build();

            consumer.Subscribe("enrollment-topic");

            while (true)
            {
                var result = consumer.Consume();
                var body = result.Message.Value;
                //var json = Encoding.UTF8.GetString(body);

                var eventData = JsonSerializer.Deserialize<EnrollmentCreatedEvent>(body);

                    Console.WriteLine($"Email Sent!!!!!: {eventData.StudentID}");
            }
        }


    }
}
