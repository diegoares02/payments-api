using Confluent.Kafka;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Payments.Application.Services;

namespace Payments.Infrastructure.Messaging.Kafka
{
    public class RiskEvaluationRequestMessage
    {
        public Guid ExternalOperationId { get; set; }
        public Guid CustomerId { get; set; }
        public decimal Amount { get; set; }
    }

    public class KafkaProducer: IMessageProducer
    {
        private readonly IProducer<Null, string> _producer;
        private readonly ILogger<KafkaProducer> _logger;
        private readonly string _topic = "risk-evaluation-request";

        public KafkaProducer(ILogger<KafkaProducer> logger)
        {
            _logger = logger;

            var config = new ProducerConfig
            {
                BootstrapServers = "localhost:9092" // Assumes Kafka is running on localhost
            };

            _producer = new ProducerBuilder<Null, string>(config).Build();
        }

        public async Task ProduceRiskEvaluationRequestAsync(Guid externalOperationId, Guid customerId, decimal amount)
        {
            var message = new RiskEvaluationRequestMessage
            {
                ExternalOperationId = externalOperationId,
                CustomerId = customerId,
                Amount = amount
            };

            var jsonMessage = JsonConvert.SerializeObject(message);

            try
            {
                var deliveryResult = await _producer.ProduceAsync(_topic, new Message<Null, string> { Value = jsonMessage });
                _logger.LogInformation(
                    "Produced message to topic {Topic}, partition {Partition}, offset {Offset}",
                    deliveryResult.Topic, deliveryResult.Partition, deliveryResult.Offset
                );
            }
            catch (ProduceException<Null, string> e)
            {
                _logger.LogError("Failed to deliver message: {Error}", e.Error.Reason);
            }
        }
    }
}
