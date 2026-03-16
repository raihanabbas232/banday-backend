using Banday.Application.Common.Interfaces;
using Banday.Infrastructure.Auth;
using Banday.Infrastructure.Hubs;
using Banday.Infrastructure.Persistence;
using Banday.Infrastructure.Persistence.Repositories;
using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Banday.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration config)
    {
        // PostgreSQL via EF Core
        services.AddDbContext<BandayDbContext>(options =>
            options.UseNpgsql(config.GetConnectionString("DefaultConnection"),
                npg => npg.MigrationsAssembly(typeof(BandayDbContext).Assembly.FullName)));

        // Repositories
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IWorkerRepository, WorkerRepository>();
        services.AddScoped<IBookingRepository, BookingRepository>();
        services.AddScoped<IScheduledJobRepository, ScheduledJobRepository>();
        services.AddScoped<IRatingRepository, RatingRepository>();

        // Auth
        services.AddScoped<IAuthService, FirebaseAuthService>();

        // Job notifier (SignalR) — registered from API project since it needs hub context
        // IJobNotifier is registered in Banday.API/Program.cs

        // Firebase Admin SDK
        if (FirebaseApp.DefaultInstance is null)
        {
            FirebaseApp.Create(new AppOptions
            {
                Credential = GoogleCredential.FromFile(
                    config["Firebase:ServiceAccountPath"]
                    ?? "firebase-service-account.json")
            });
        }

        return services;
    }
}