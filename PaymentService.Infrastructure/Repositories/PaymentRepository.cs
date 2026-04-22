using Microsoft.EntityFrameworkCore;
using PaymentService.Domain.Entities;
using PaymentService.Domain.Interfaces;
using PaymentService.Infrastructure.Context;

namespace PaymentService.Infrastructure.Repositories
{
    public class PaymentRepository : IPaymentRepository
    {
        PaymentContext cc;
        public PaymentRepository(PaymentContext cc)
        {
            this.cc = cc;
        }

        public async Task AddAsync(Payment payment)
        {
            
            await this.cc.AddAsync(payment);
            await this.cc.SaveChangesAsync();
        }

        public async Task<ICollection<Payment>> GetAllPayments()
        {
            return await cc.Payments.ToListAsync();
        }

        public async Task<Payment?> GetByIdAsync(Int64 id)
        {
            return await cc.Payments.FindAsync(id);
        }

        public async Task UpdateAsync(Payment payment)
        {
            cc.Payments.Update(payment);
            await cc.SaveChangesAsync();
        }
    }
}
