using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentService.Domain.Entities
{
    public class Payment
    {
        public Int64 PaymentID { get;  set; }
        public Int64 StudentID { get;  set; }
        public Int64 CourseID { get;  set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string Status { get;  set; }
        //public void MarkAsPaid()
        //{
        //    Status = "Paid";
        //}
    }
}
