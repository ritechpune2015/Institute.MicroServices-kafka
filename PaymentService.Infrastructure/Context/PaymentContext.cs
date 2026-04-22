using Microsoft.EntityFrameworkCore;
using PaymentService.Domain.Entities;


namespace PaymentService.Infrastructure.Context
{
    public class PaymentContext:DbContext
    {
        public PaymentContext(DbContextOptions<PaymentContext> options) : base(options)
        {
        }
        public DbSet<Payment> Payments { get; set; }
    }
}
