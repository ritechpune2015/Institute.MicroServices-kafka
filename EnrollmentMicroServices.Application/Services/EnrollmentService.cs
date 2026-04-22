using AutoMapper;
using BuildingBlocks.Events.Events;
using EnrollmentMicroServices.Application.Dtos;
using EnrollmentMicroServices.Domain.Interfaces;
using EnrollmentServices.Domain.Entities;
using EnrollmentServices.Infrastructure.Messaging;


namespace EnrollmentMicroServices.Application.Services
{
    public class EnrollmentService
    {
        private readonly IEnrollmentRepo _repo;
        private readonly IMapper _mapper;
        private readonly HttpClient _httpClient;
        private readonly EnrollmentPublisher _publisher;
        public EnrollmentService(IEnrollmentRepo repo,IMapper map, HttpClient http, EnrollmentPublisher publisher)
        {
            this._repo = repo;
            this._mapper = map;
            this._httpClient = http;
            _publisher = publisher;
        }
        public async Task<EnrollmentDto> AddEnrollment(EnrollmentCreateDto enrollment)
        {

            var sresp=await this._httpClient.GetAsync($"http://localhost:5244/api/StudentAPI/{enrollment.StudentID}");
            if(!sresp.IsSuccessStatusCode)
                throw new Exception($"Student with ID: {enrollment.StudentID} not found.");

            var cresp = await this._httpClient.GetAsync($"http://localhost:5210/api/CourseAPI/{enrollment.CourseID}");
            if (!cresp.IsSuccessStatusCode)
                throw new Exception($"Course with ID: {enrollment.CourseID} not found.");

            Enrollment rec = this._mapper.Map<Enrollment>(enrollment);
            var res = await this._repo.Add(rec);

            await _publisher.Publish("enrollment-topic",new EnrollmentCreatedEvent
            {
                StudentID = enrollment.StudentID,
                CourseID =enrollment.CourseID,
                Amount = enrollment.FinalFees,
                Status ="Pending"
            });


            var result = this._mapper.Map<EnrollmentDto>(res);
            return result;
        }

        public async Task<ICollection<EnrollmentDto>> GetAllEnrollments()
        {
            var res = await this._repo.GetAll();
            var result = this._mapper.Map<List<EnrollmentDto>>(res);
            return result;
        }
    }
}
