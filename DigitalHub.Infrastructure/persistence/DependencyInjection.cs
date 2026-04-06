using DigitalHub.Application.Interfaces.IBackgroundServices;
using DigitalHub.Application.Interfaces.IRepository;
using DigitalHub.Application.Interfaces.IServices;
using DigitalHub.Application.Services;
using DigitalHub.Infrastructure.BackgroundServices;
using DigitalHub.Infrastructure.Repositories;
using DigitalHub.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace DigitalHub.Infrastructure.persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)));

        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()); 
        });

        services.AddScoped<IAuditRepository, AuditRepository>();
        services.AddSingleton<IAuditQueue, AuditQueue>();
        services.AddHostedService<AuditBackgroundWorker>();


        services.AddScoped<IUserService, UserService>();
        services.AddScoped<ICourseService, CourseService>();


        return services;
    }
}
