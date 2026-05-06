using Microsoft.EntityFrameworkCore;
using MiniRent.Backend.Data;
using MiniRent.Backend.Services;
using MiniRent.Backend.Services.Interfaces;
using MiniRent.Backend.Mapping;

namespace MiniRent.Backend;

public static class DependencyInjection
{
    public static IServiceCollection AddBackendServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // ── Database ─────────────────────────────────────────────────────────────
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly("MiniRent.Backend")));

        // ── AutoMapper ───────────────────────────────────────────────────────────
        services.AddAutoMapper(cfg => {}, typeof(MappingProfile).Assembly);

        // ── Services ─────────────────────────────────────────────────────────────
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IPropertyService, PropertyService>();
        services.AddScoped<IRentalService, RentalService>();
        services.AddScoped<IInquiryService, InquiryService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<ISearchService, SearchService>();
        services.AddScoped<IFeedbackService, FeedbackService>();
        services.AddScoped<IFileService, FileService>();
        services.AddScoped<IEmailService, EmailService>();
        services.AddScoped<INotificationService, NotificationService>();

        return services;
    }
}

