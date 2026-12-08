using API.Handlers;
using API.Hubs;
using BLL;

namespace API;

public class Program
{
    public static void Main(string[] args)
    {
        var AllowFrontendOriginHttp = "http://localhost:3000";
        var AllowFrontendOriginHttps = "https://localhost:3000";
        var AllowFrontendOriginAzure = "https://agon-web-h0gubugtc2eebghn.austriaeast-01.azurewebsites.net";

        var builder = WebApplication.CreateBuilder(args);
        
        builder.Services.AddBusinessLogic(builder.Configuration);

        if (!builder.Environment.IsDevelopment())
        {
            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.Cookie.SameSite = SameSiteMode.None;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            });
        }

        builder.Services.AddAuthorization();
        builder.Services.AddControllers();
        builder.Services.AddSignalR();
        builder.Services.AddProblemDetails(options =>
        {
            options.CustomizeProblemDetails = ctx =>
            {
                ctx.ProblemDetails.Extensions["traceId"] = ctx.HttpContext.TraceIdentifier;
                ctx.ProblemDetails.Extensions["timestamp"] = DateTime.UtcNow;
                ctx.ProblemDetails.Instance = $"{ctx.HttpContext.Request.Method} {ctx.HttpContext.Request.Path}";
            };
        });
        builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
        builder.Services.AddAuthorizationBuilder()
            .AddPolicy("Athlete", policy =>
                policy.RequireRole("Athlete"))
            .AddPolicy("Trainer", policy =>
                policy.RequireRole("Trainer"));
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();
        builder.Services.AddHealthChecks();

        var app = builder.Build();
    
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseExceptionHandler();
        app.UseStatusCodePages();
        app.UseHttpsRedirection();
        app.UseRouting();
        app.UseCors(policy =>
        {
            policy.WithOrigins(AllowFrontendOriginHttp, AllowFrontendOriginHttps, AllowFrontendOriginAzure)
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials();
        });
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapAuthEndpoints();
        app.MapControllers();
        app.MapHub<DiscussionHub>("/hubs/discussion");
        app.MapHealthChecks("/health");
        app.MapGet("/", () => "Az API fut!");

        app.Run();
    }
}