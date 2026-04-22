using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnrollmentMicroServices.Application.Dtos
{
    public class EnrollmentCreateDto
    {
        public Int64 StudentID { get; set; }
        public Int64 CourseID { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public decimal FinalFees { get; set; }
    }
}
