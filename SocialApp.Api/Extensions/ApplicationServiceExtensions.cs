using Microsoft.EntityFrameworkCore;
using SocialApp.Api.Data;
using SocialApp.Api.Interfaces;
using SocialApp.Api.Services;

namespace SocialApp.Api.Extensions;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, 
        IConfiguration configuration)
    {
        services.AddControllers();

        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseSqlite(configuration.GetConnectionString("DefaultConnection"));
        });

        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();

        services.AddCors();

        services.AddScoped<ITokenService, TokenService>();

        return services;
    }
}
