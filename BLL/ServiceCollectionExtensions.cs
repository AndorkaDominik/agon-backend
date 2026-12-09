using AutoMapper;
using BLL.Mapping;
using BLL.Services;
using DAL;
using DAL.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace BLL;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddBusinessLogic(this IServiceCollection services, IConfiguration configuration)
    {

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        services.AddIdentityApiEndpoints<User>(options =>
        {
            options.SignIn.RequireConfirmedAccount = false;
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequiredLength = 6;
        })
        .AddRoles<IdentityRole>()
        .AddEntityFrameworkStores<ApplicationDbContext>()
        .AddDefaultTokenProviders();

        services.AddSingleton<IEmailSender<User>, DummyEmailSender>();

        var mapperConfig = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<MappingProfile>();
        }, LoggerFactory.Create(builder => { }));

        services.AddSingleton(sp => mapperConfig.CreateMapper());
       
        services.AddScoped<AuthService>();
        services.AddScoped<UserService>();
        services.AddScoped<WorkoutSessionService>();
        services.AddScoped<WorkoutXpCalculatorService>();
        services.AddScoped<AthleteProgressCalculatorService>();
        services.AddScoped<WorkoutPlanService>();
        services.AddScoped<AthleteService>();
        services.AddScoped<TrainerService>();
        services.AddScoped<DiscussionService>();

        return services;
    }

    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapIdentityApi<User>();
        return app;
    }
}
