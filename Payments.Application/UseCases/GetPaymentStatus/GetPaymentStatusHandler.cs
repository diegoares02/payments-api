using Payments.Application.Services;
using Payments.Domain.Entities;

namespace Payments.Application.UseCases.GetPaymentStatus
{
    public interface IGetPaymentStatusHandler
    {
        Task<Payment> Handle(GetPaymentStatusQuery query, CancellationToken cancellationToken);
    }
    public class GetPaymentStatusHandler : IGetPaymentStatusHandler
    {
        private readonly IPaymentRepository _paymentRepository;

        public GetPaymentStatusHandler(IPaymentRepository paymentRepository)
        {
            _paymentRepository = paymentRepository;
        }

        public async Task<Payment> Handle(GetPaymentStatusQuery query, CancellationToken cancellationToken)
        {
            var payment = await _paymentRepository.GetByExternalOperationIdAsync(query.ExternalOperationId);

            return payment;
        }
    }
}
