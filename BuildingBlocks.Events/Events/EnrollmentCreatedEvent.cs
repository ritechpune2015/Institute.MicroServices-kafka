using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuildingBlocks.Events.Events
{
    public class EnrollmentCreatedEvent
    {
        public Int64 StudentID { get; set; }
        public Int64 CourseID { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; }
    }
}
