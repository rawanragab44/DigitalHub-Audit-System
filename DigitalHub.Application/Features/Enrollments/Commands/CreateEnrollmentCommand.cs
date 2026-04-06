using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitalHub.Application.Features.Enrollments.Commands
{
    public record CreateEnrollmentCommand(int UserId, int CourseId) : IRequest<int>;
    
}
