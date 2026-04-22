
using Confluent.Kafka;

using System.Text.Json;


namespace EnrollmentServices.Infrastructure.Messaging
{
    public class EnrollmentPublisher
    {
        public async Task Publish(string topic, object data)
        {
            var config = new ProducerConfig
            {
                BootstrapServers = "localhost:9092"
            };


            using var producer = new ProducerBuilder<Null, string>(config).Build();

            var message = JsonSerializer.Serialize(data);

            await producer.ProduceAsync(topic, new Message<Null, string>
            {
                Value = message
            });
        }
    }
}
