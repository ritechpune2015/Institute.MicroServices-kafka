using PaymentService.Application.Dtos;
using PaymentService.Domain.Interfaces;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentService.Application.Services
{
    public class PaymentServices
    {
        IPaymentRepository _repo;

        public PaymentServices(IPaymentRepository repo)
        {
            _repo = repo;
        }
        public async Task<ICollection<PaymentDto>> GetAll()
        {
            var res = (from t in await this._repo.GetAllPayments()
                       select new PaymentDto
                       {
                           PaymentID = t.PaymentID,
                           Amount = t.Amount,
                           PaymentDate = t.PaymentDate,
                           StudentID = t.StudentID,
                           CourseID = t.CourseID
                       }).ToList();


            return res;
        }
    }
}
