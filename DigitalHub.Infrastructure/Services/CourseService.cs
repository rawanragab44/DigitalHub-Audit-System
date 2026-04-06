using DigitalHub.Application.Dtos;
using DigitalHub.Application.Interfaces.IRepository;
using DigitalHub.Application.Interfaces.IServices;
using DigitalHub.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitalHub.Infrastructure.Services
{
    public class CourseService : ICourseService
    {
        private readonly IGenericRepository<Course> _repo;
        public CourseService(IGenericRepository<Course> repo) => _repo = repo;

        public async Task<IEnumerable<CourseDto>> GetAllAsync() =>
            (await _repo.GetAllAsync()).Select(c => new CourseDto(c.Id, c.Title, c.Description, c.Price));

        public async Task<int> CreateAsync(CreateCourseDto dto)
        {
            var course = new Course { Title = dto.Title, Description = dto.Description, Price = dto.Price };
            await _repo.AddAsync(course);
            await _repo.SaveChangesAsync();
            return course.Id;
        }
    }
}
