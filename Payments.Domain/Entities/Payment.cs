namespace Payments.Domain.Entities
{
    public enum PaymentStatus
    {
        Evaluating,
        Accepted,
        Denied
    }
    public class Payment
    {
        public Guid Id { get; internal set; }
        public Guid ExternalOperationId { get; internal set; }
        public Guid CustomerId { get; internal set; }
        public Guid ServiceProviderId { get; internal set; }
        public int PaymentMethodId { get; internal set; }
        public decimal Amount { get; internal set; }
        public PaymentStatus Status { get; internal set; }
        public DateTime CreatedAt { get; internal set; }
        public DateTime UpdatedAt { get; internal set; }

        public static Payment CreateNew(Guid customerId, Guid serviceProviderId, int paymentMethodId, decimal amount)
        {
            return new Payment
            {
                Id = Guid.NewGuid(),
                ExternalOperationId = Guid.NewGuid(),
                CustomerId = customerId,
                ServiceProviderId = serviceProviderId,
                PaymentMethodId = paymentMethodId,
                Amount = amount,
                Status = PaymentStatus.Evaluating, //Initial state
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
        }

        public void UpdateStatus(string newStatus)
        {
            if (Enum.TryParse<PaymentStatus>(newStatus, true, out var status))
            {
                this.Status = status;
                this.UpdatedAt = DateTime.UtcNow;
            }
            else
            {
                throw new ArgumentException($"Invalid payment status: {newStatus}");
            }
        }
    }
}
