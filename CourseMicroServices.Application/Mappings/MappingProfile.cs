using AutoMapper;
using CourseMicroServices.Application.Dtos;
using CourseMicroServices.Domain.Entities;

namespace CourseMicroServices.Application.Mappings
{
    public class MappingProfile:Profile
    {
            public MappingProfile()
            {
                CreateMap<Course,CourseDto>().ReverseMap();
                CreateMap<Course,CourseCreateDto>().ReverseMap();
             }
    }
}
