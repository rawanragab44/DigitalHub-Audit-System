using DigitalHub.Application.Interfaces.IRepository;
using DigitalHub.Domain.Entities;
using DigitalHub.Infrastructure.persistence;

namespace DigitalHub.Infrastructure.Repositories;

public class AuditRepository : GenericRepository<AuditLog>, IAuditRepository
{
    public AuditRepository(ApplicationDbContext context) : base(context) { }
}
