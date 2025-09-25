using Confluent.Kafka;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace Payments.Infrastructure.Simulators
{
    public class RiskEvaluationRequest
    {
        public Guid ExternalOperationId { get; set; }
        public Guid CustomerId { get; set; }
        public decimal Amount { get; set; }
    }

    public class RiskEvaluationResponse
    {
        public Guid ExternalOperationId { get; set; }
        public string Status { get; set; }
    }
    public class RiskEvaluationSimulator : BackgroundService
    {
        private readonly ILogger<RiskEvaluationSimulator> _logger;
        private readonly IConsumer<Ignore, string> _consumer;
        private readonly IProducer<Null, string> _producer;
        private readonly string _requestTopic = "risk-evaluation-request";
        private readonly string _responseTopic = "risk-evaluation-response";

        private static readonly Dictionary<Guid, decimal> DailyCustomerAccumulatedAmount = new Dictionary<Guid, decimal>();

        public RiskEvaluationSimulator(ILogger<RiskEvaluationSimulator> logger)
        {
            _logger = logger;

            var consumerConfig = new ConsumerConfig
            {
                BootstrapServers = "localhost:9092",
                GroupId = "risk-evaluation-simulator-group",
                AutoOffsetReset = AutoOffsetReset.Earliest,
                EnableAutoCommit = true
            };

            var producerConfig = new ProducerConfig
            {
                BootstrapServers = "localhost:9092"
            };

            _consumer = new ConsumerBuilder<Ignore, string>(consumerConfig).Build();
            _producer = new ProducerBuilder<Null, string>(producerConfig).Build();
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Risk Evaluation Simulator service is starting.");
            _consumer.Subscribe(_requestTopic);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var consumeResult = _consumer.Consume(stoppingToken);
                    var message = consumeResult.Message.Value;
                    _logger.LogInformation("Simulator received message: {Message}", message);

                    var request = JsonConvert.DeserializeObject<RiskEvaluationRequest>(message);
                    string status = EvaluateRisk(request);

                    var response = new RiskEvaluationResponse
                    {
                        ExternalOperationId = request.ExternalOperationId,
                        Status = status
                    };

                    var jsonResponse = JsonConvert.SerializeObject(response);

                    await _producer.ProduceAsync(_responseTopic, new Message<Null, string> { Value = jsonResponse });
                    _logger.LogInformation("Simulator sent response: {Response}", jsonResponse);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError("An error occurred in the simulator: {Error}", ex.Message);
                }
            }

            _consumer.Close();
            _producer.Flush();
            _producer.Dispose();
            _logger.LogInformation("Risk Evaluation Simulator service is stopping.");
        }

        private string EvaluateRisk(RiskEvaluationRequest request)
        {
            lock (DailyCustomerAccumulatedAmount)
            {
                if (request.Amount > 2000)
                {
                    _logger.LogInformation("Amount > 2000. Denying payment.");
                    return "denied";
                }

                if (!DailyCustomerAccumulatedAmount.ContainsKey(request.CustomerId))
                {
                    DailyCustomerAccumulatedAmount[request.CustomerId] = 0;
                }

                if (DailyCustomerAccumulatedAmount[request.CustomerId] + request.Amount > 5000)
                {
                    _logger.LogInformation("Daily accumulated amount exceeds 5000 Bs. Denying payment.");
                    return "denied";
                }

                DailyCustomerAccumulatedAmount[request.CustomerId] += request.Amount;
                _logger.LogInformation("Payment accepted. New accumulated amount for {CustomerId}: {Amount}", request.CustomerId, DailyCustomerAccumulatedAmount[request.CustomerId]);
                return "accepted";
            }
        }

        public override void Dispose()
        {
            _consumer.Dispose();
            base.Dispose();
        }
    }
}
