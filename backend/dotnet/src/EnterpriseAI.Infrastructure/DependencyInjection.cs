using EnterpriseAI.Application.Abstractions.AI;
using EnterpriseAI.Application.Abstractions.Persistence;
using EnterpriseAI.Application.Authentication.Login;
using EnterpriseAI.Application.Authentication.Register;
using EnterpriseAI.Application.Conversations.CreateConversation;
using EnterpriseAI.Application.Conversations.GetConversations;
using EnterpriseAI.Application.Conversations.GetMessages;
using EnterpriseAI.Application.Conversations.SendMessage;
using EnterpriseAI.Infrastructure.AI;
using EnterpriseAI.Infrastructure.Authentication;
using EnterpriseAI.Infrastructure.Persistence;
using EnterpriseAI.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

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

        services.Configure<AIOptions>(configuration.GetSection(AIOptions.SectionName));

        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));

        services.AddScoped<RegisterHandler>();
        services.AddScoped<LoginHandler>();

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();

        services.AddScoped<CreateConversationHandler>();
        services.AddScoped<SendMessageHandler>();
        services.AddScoped<GetConversationsHandler>();
        services.AddScoped<GetMessagesHandler>();

        services.Configure<AIOptions>(configuration.GetSection(AIOptions.SectionName));
        
        services.AddHttpClient<IAIService, FastApiAIService>(
        (serviceProvider, client) =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<AIOptions>>();

            var aiSevice = 
                options.Value
                ?? throw new InvalidOperationException(
                    "AI Service configuration is missing.");

            client.BaseAddress = new Uri(aiSevice.BaseUrl);

            client.Timeout = TimeSpan.FromSeconds(60);
        });

        return services;
    }
}