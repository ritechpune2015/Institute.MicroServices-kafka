using AutoMapper;
using EnrollmentMicroServices.Application.Dtos;
using EnrollmentServices.Domain.Entities;


namespace EnrollmentServices.Application.Mappings
{
    public class MappingProfile:Profile
    {
            public MappingProfile()
            {
                CreateMap<Enrollment,EnrollmentDto>().ReverseMap();
                CreateMap<Enrollment,EnrollmentCreateDto>().ReverseMap();
             }
    }
}
