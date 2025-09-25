namespace Payments.Application.Services
{
    public interface IMessageProducer
    {
        Task ProduceRiskEvaluationRequestAsync(Guid externalOperationId, Guid customerId, decimal amount);
    }
}
