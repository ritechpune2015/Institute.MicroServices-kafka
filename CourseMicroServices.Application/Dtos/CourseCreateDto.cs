

namespace CourseMicroServices.Application.Dtos
{
    public class CourseCreateDto
    {
        public string CourseName { get; set; }
        public int Duration { get; set; }
        public decimal Fees { get; set; }
    }
}
