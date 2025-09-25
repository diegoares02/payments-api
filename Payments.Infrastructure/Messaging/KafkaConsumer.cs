using Confluent.Kafka;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Payments.Application.UseCases.ReceiveRiskEvaluation;

namespace Payments.Infrastructure.Messaging
{
    public class RiskEvaluationMessage
    {
        public Guid ExternalOperationId { get; set; }
        public string Status { get; set; }
    }
    public class KafkaConsumer : BackgroundService
    {
        private readonly ILogger<KafkaConsumer> _logger;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly string _topic = "risk-evaluation-response";
        private readonly IConsumer<Ignore, string> _consumer;

        public KafkaConsumer(ILogger<KafkaConsumer> logger, IServiceScopeFactory scopeFactory)
        {
            _logger = logger;
            _scopeFactory = scopeFactory;

            var config = new ConsumerConfig
            {
                BootstrapServers = "localhost:9092",
                GroupId = "payments-service-group",
                AutoOffsetReset = AutoOffsetReset.Earliest,
                EnableAutoCommit = false
            };

            _consumer = new ConsumerBuilder<Ignore, string>(config).Build();
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Kafka consumer service is starting.");
            _consumer.Subscribe(_topic);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var consumeResult = _consumer.Consume(stoppingToken);
                    var message = consumeResult.Message.Value;

                    _logger.LogInformation("Received message from Kafka: {Message}", message);

                    using (var scope = _scopeFactory.CreateScope())
                    {
                        var handler = scope.ServiceProvider.GetRequiredService<IReceiveRiskEvaluationHandler>();
                        var parsedMessage = JsonConvert.DeserializeObject<RiskEvaluationMessage>(message);

                        var command = new ReceiveRiskEvaluationCommand(
                            parsedMessage.ExternalOperationId,
                            parsedMessage.Status
                        );

                        await handler.Handle(command, stoppingToken);

                        _consumer.Commit(consumeResult);
                        _logger.LogInformation("Message committed successfully.");
                    }
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (ConsumeException e)
                {
                    _logger.LogError("Error consuming Kafka message: {Error}", e.Error.Reason);
                }
                catch (Exception ex)
                {
                    _logger.LogError("An unexpected error occurred: {Error}", ex.Message);
                }
            }

            _consumer.Close();
            _logger.LogInformation("Kafka consumer service is stopping.");
        }

        public override void Dispose()
        {
            _consumer.Dispose();
            base.Dispose();
        }
    }
}
