namespace Payments.Application.UseCases.ReceiveRiskEvaluation
{
    public class ReceiveRiskEvaluationCommand
    {
        public Guid ExternalOperationId { get; }
        public string Status { get; }

        public ReceiveRiskEvaluationCommand(Guid externalOperationId, string status)
        {
            ExternalOperationId = externalOperationId;
            Status = status;
        }
    }
}
