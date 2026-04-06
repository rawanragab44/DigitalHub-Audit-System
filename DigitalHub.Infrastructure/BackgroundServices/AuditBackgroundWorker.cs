using DigitalHub.Application.Interfaces.IBackgroundServices;
using DigitalHub.Application.Interfaces.IRepository; // تأكدي من الـ namespace ده
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace DigitalHub.Infrastructure.BackgroundServices;

public class AuditBackgroundWorker : BackgroundService
{
    private readonly IAuditQueue _queue;
    private readonly IServiceProvider _serviceProvider; 
    private readonly ILogger<AuditBackgroundWorker> _logger;

    public AuditBackgroundWorker(IAuditQueue queue, IServiceProvider serviceProvider, ILogger<AuditBackgroundWorker> logger)
    {
        _queue = queue;
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Audit Background Worker is starting.");

        while (!stoppingToken.IsCancellationRequested)
        {
            var auditLog = await _queue.DequeueAsync(stoppingToken);

            try
            {
                using (var scope = _serviceProvider.CreateScope())
                {
                    var repo = scope.ServiceProvider.GetRequiredService<IAuditRepository>();

                    await repo.AddAsync(auditLog);
                    await repo.SaveChangesAsync();

                    _logger.LogInformation("Audit Log saved successfully in background for Action: {Action}", auditLog.Action);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred saving audit log in background.");
            }
        }
    }
}
