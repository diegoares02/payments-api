using Microsoft.EntityFrameworkCore;
using Payments.Application.Services;
using Payments.Domain.Entities;

namespace Payments.Infrastructure.Data.Repositories
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly PaymentsDbContext _dbContext;

        public PaymentRepository(PaymentsDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Payment> CreateAsync(Payment payment)
        {
            await _dbContext.Payments.AddAsync(payment);
            await _dbContext.SaveChangesAsync();
            return payment;
        }

        public async Task<Payment> GetByExternalOperationIdAsync(Guid externalOperationId)
        {
            return await _dbContext.Payments
                                   .AsNoTracking()
                                   .SingleOrDefaultAsync(p => p.ExternalOperationId == externalOperationId);
        }

        public async Task UpdateAsync(Payment payment)
        {
            _dbContext.Payments.Update(payment);
            await _dbContext.SaveChangesAsync();
        }
    }
}
