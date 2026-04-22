using PaymentService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentService.Domain.Interfaces
{
    public interface IPaymentRepository
    {
         Task<Payment?> GetByIdAsync(Int64 id);
        Task<ICollection<Payment>> GetAllPayments();
        Task AddAsync(Payment payment);
        Task UpdateAsync(Payment payment);
    }
}
