using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitalHub.Application.Features.Enrollments.Events
{
    public record EnrollmentCreatedEvent(
    int UserId,
    string Action,
    string EntityName,
    string EntityId,
    DateTime Timestamp,
    string Metadata) : INotification;
}
