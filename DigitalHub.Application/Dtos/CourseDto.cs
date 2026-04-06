using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitalHub.Application.Dtos
{
    public record CreateCourseDto(string Title, string Description, decimal Price);
    public record CourseDto(int Id, string Title, string Description, decimal Price);
}
