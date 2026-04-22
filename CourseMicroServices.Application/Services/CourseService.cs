
using AutoMapper;
using CourseMicroServices.Application.Dtos;
using CourseMicroServices.Application.Interfaces;
using CourseMicroServices.Domain.Entities;

namespace CourseMicroServices.Application.Services
{
    public class CourseService
    {
        ICourseRepo repo;
        IMapper _mapper;
        public CourseService(ICourseRepo repo,IMapper map)
        {
            this.repo = repo;
            this._mapper = map;
        }

        public async Task<CourseDto> AddCourse(CourseCreateDto crec)
        {
            Course rec = this._mapper.Map<Course>(crec);

            var res = await this.repo.Add(rec);

            var result = this._mapper.Map<CourseDto>(res);
            return result;
        }


        public async Task<ICollection<CourseDto>> GetAllCourses()
        {
            var res = await this.repo.GetAll();
            var result = this._mapper.Map<List<CourseDto>>(res);
            return result;
        }

        public async Task<CourseDto> GetCourseByID(long id)
        {
            var res = await this.repo.GetByID(id);
            var result = this._mapper.Map<CourseDto>(res);
            return result;
        }

    }
}
