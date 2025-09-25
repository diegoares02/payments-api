namespace Payments.Application.UseCases.GetPaymentStatus
{
    public class GetPaymentStatusQuery
    {
        public Guid ExternalOperationId { get; }

        public GetPaymentStatusQuery(Guid externalOperationId)
        {
            ExternalOperationId = externalOperationId;
        }
    }
}
