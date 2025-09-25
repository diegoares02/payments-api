using Payments.Application.Services;
using Payments.Domain.Entities;

namespace Payments.Application.UseCases.CreatePayment
{
    public interface ICreatePaymentHandler
    {
        Task<Payment> Handle(CreatePaymentCommand command, CancellationToken cancellationToken);
    }
    public class CreatePaymentHandler : ICreatePaymentHandler
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly IMessageProducer _messageProducer;

        public CreatePaymentHandler(IPaymentRepository paymentRepository, IMessageProducer messageProducer)
        {
            _paymentRepository = paymentRepository;
            _messageProducer = messageProducer;
        }

        public async Task<Payment> Handle(CreatePaymentCommand command, CancellationToken cancellationToken)
        {
            var payment = Payment.CreateNew(
                command.CustomerId,
                command.ServiceProviderId,
                command.PaymentMethodId,
                command.Amount);

            var createdPayment = await _paymentRepository.CreateAsync(payment);

            await _messageProducer.ProduceRiskEvaluationRequestAsync(
                createdPayment.ExternalOperationId,
                createdPayment.CustomerId,
                createdPayment.Amount);

            return createdPayment;
        }
    }
}
