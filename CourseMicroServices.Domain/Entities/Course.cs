

namespace CourseMicroServices.Domain.Entities
{
    public class Course
    {
        public Int64 CourseID { get; set; }
        public string CourseName { get; set; }
        public int Duration { get; set; }
        public decimal Fees { get; set; }
    }
}
