using DigitalHub.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitalHub.Application.Interfaces.IRepository
{
    public interface IAuditRepository : IGenericRepository<AuditLog>
    {
    }
}
