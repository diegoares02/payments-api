namespace Payments.Application.UseCases.CreatePayment
{
    public class CreatePaymentCommand
    {
        public Guid CustomerId { get; }
        public Guid ServiceProviderId { get; }
        public int PaymentMethodId { get; }
        public decimal Amount { get; }

        public CreatePaymentCommand(Guid customerId, Guid serviceProviderId, int paymentMethodId, decimal amount)
        {
            CustomerId = customerId;
            ServiceProviderId = serviceProviderId;
            PaymentMethodId = paymentMethodId;
            Amount = amount;
        }
    }
}
