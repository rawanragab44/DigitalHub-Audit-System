using DigitalHub.Application.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitalHub.Application.Interfaces.IServices
{
    public interface ICourseService
    {
        Task<IEnumerable<CourseDto>> GetAllAsync();
        Task<int> CreateAsync(CreateCourseDto dto);
    }
}
