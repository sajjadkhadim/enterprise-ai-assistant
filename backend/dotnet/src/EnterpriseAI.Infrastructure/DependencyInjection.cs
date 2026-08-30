using EnterpriseAI.Application.Abstractions.Persistence;
using EnterpriseAI.Infrastructure.Persistence;
using EnterpriseAI.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EnterpriseAI.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"));
        });

        services.AddScoped<IConversationRepository, ConversationRepository>();

        services.AddScoped<IMessageRepository, MessageRepository>();

        return services;
    }
}