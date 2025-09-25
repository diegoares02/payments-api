using Payments.Domain.Entities;

namespace Payments.Application.Services
{
    public interface IRiskEvaluationService
    {
        Task EvaluatePaymentAsync(Payment payment);
    }
}
