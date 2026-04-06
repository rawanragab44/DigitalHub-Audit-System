using DigitalHub.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitalHub.Application.Interfaces.IBackgroundServices
{
    public interface IAuditQueue
    {
        void QueueAuditLog(AuditLog log);
        Task<AuditLog> DequeueAsync(CancellationToken cancellationToken);
    }
}
