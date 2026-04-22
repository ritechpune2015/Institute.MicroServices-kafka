using AutoMapper;
using StudentSerices.Application.Dtos;
using StudentServices.Domain.Entities;


namespace StudentSerices.Application.Configurations
{
    internal class MappingProfile:Profile
    {

        public MappingProfile()
        {
            CreateMap<Student, StudentDto>().ReverseMap();
            CreateMap<Student, StudentCreateDto>().ReverseMap();    
        }
    }
}
