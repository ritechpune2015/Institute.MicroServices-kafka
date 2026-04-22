using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnrollmentServices.Domain.Entities
{
    public class Enrollment
    {
        public Int64 EnrollmentID { get; set; }
        public Int64 StudentID { get; set; }
        public Int64 CourseID { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public decimal FinalFees { get; set; }

    }
}
