using System.Text;
using EnterpriseAI.Api.Authentication;
using EnterpriseAI.Application.Abstractions.Authentication;
using EnterpriseAI.Application.Conversations.CreateConversation;
using EnterpriseAI.Application.Conversations.GetConversations;
using EnterpriseAI.Application.Conversations.GetMessages;
using EnterpriseAI.Application.Conversations.SendMessage;
using EnterpriseAI.Infrastructure;
using EnterpriseAI.Infrastructure.Authentication;
using EnterpriseAI.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

const string AngularCorsPolicy = "AngularCorsPolicy";

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy(
        AngularCorsPolicy,
        policy =>
        {
            policy
                .WithOrigins("http://localhost:4200")
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
});

builder.Services.AddControllers();

builder.Services.AddInfrastructure(
    builder.Configuration);
    
// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUser,CurrentUser>();

var jwtSection =
    builder.Configuration.GetSection(
        JwtOptions.SectionName);

var jwtOptions =
    jwtSection.Get<JwtOptions>()
    ?? throw new InvalidOperationException(
        "JWT configuration is missing.");

builder.Services
    .AddAuthentication(
        JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,

                ValidIssuer = jwtOptions.Issuer,
                ValidAudience = jwtOptions.Audience,

                IssuerSigningKey =
                    new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(
                            jwtOptions.SecretKey))
            };
    });

builder.Services.AddAuthorization();

builder.Services.AddScoped<CreateConversationHandler>();
builder.Services.AddScoped<SendMessageHandler>();
builder.Services.AddScoped<GetConversationsHandler>();
builder.Services.AddScoped<GetMessagesHandler>();

var app = builder.Build();

app.UseCors(AngularCorsPolicy);

// using (var scope = app.Services.CreateScope())
// {
//     var dbContext =
//         scope.ServiceProvider
//             .GetRequiredService<AppDbContext>();

//     await DevelopmentDataSeeder.SeedAsync(dbContext);
// }

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/health", () =>
{
    var health = new {
        Status = "Healthy",
        Timestamp = DateTime.UtcNow        
    };
    return health;
})
.WithName("GetHealthStatus");

app.MapControllers();

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
