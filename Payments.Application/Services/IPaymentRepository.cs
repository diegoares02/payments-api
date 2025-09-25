using Payments.Domain.Entities;

namespace Payments.Application.Services
{
    public interface IPaymentRepository
    {
        Task<Payment> CreateAsync(Payment payment);

        Task<Payment> GetByExternalOperationIdAsync(Guid externalOperationId);

        Task UpdateAsync(Payment payment);
    }
}
