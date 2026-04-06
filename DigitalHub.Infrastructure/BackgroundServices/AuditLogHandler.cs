using DigitalHub.Application.Features.Enrollments.Events;
using DigitalHub.Application.Interfaces.IBackgroundServices;
using DigitalHub.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;

namespace DigitalHub.Infrastructure.BackgroundServices;

public class AuditLogHandler : INotificationHandler<EnrollmentCreatedEvent>
{
    private readonly IAuditQueue _queue;
    private readonly ILogger<AuditLogHandler> _logger;

    public AuditLogHandler(IAuditQueue queue, ILogger<AuditLogHandler> logger)
    {
        _queue = queue;
        _logger = logger;
    }

    public Task Handle(EnrollmentCreatedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Queuing Audit Log for User: {UserId}", notification.UserId);

        var auditLog = new AuditLog
        {
            UserId = notification.UserId,
            Action = notification.Action,
            EntityName = notification.EntityName,
            EntityId = notification.EntityId,
            CreatedAt = notification.Timestamp,
            Metadata = notification.Metadata
        };

        _queue.QueueAuditLog(auditLog);

        return Task.CompletedTask;
    }
}
