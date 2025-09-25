using Payments.Application.Services;

namespace Payments.Application.UseCases.ReceiveRiskEvaluation
{
    public interface IReceiveRiskEvaluationHandler
    {
        Task Handle(ReceiveRiskEvaluationCommand command, CancellationToken cancellationToken);
    }
    public class ReceiveRiskEvaluationHandler : IReceiveRiskEvaluationHandler
    {
        private readonly IPaymentRepository _paymentRepository;

        public ReceiveRiskEvaluationHandler(IPaymentRepository paymentRepository)
        {
            _paymentRepository = paymentRepository;
        }

        public async Task Handle(ReceiveRiskEvaluationCommand command, CancellationToken cancellationToken)
        {
            var payment = await _paymentRepository.GetByExternalOperationIdAsync(command.ExternalOperationId);

            if (payment == null)
            {
                return;
            }

            payment.UpdateStatus(command.Status);

            await _paymentRepository.UpdateAsync(payment);
        }
    }
}
