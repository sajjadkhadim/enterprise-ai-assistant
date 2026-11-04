using EnterpriseAI.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseAI.Infrastructure.Persistence;

public static class DevelopmentDataSeeder
{
    public static async Task SeedAsync(
        AppDbContext dbContext,
        CancellationToken cancellationToken = default)
    {
        // if (await dbContext.Users.AnyAsync(cancellationToken))
        // {
        //     return;
        // }

        var user = User.Create(
            "demo@example.com",
            "Demo User",
            BCrypt.Net.BCrypt.HashPassword("password123"));

        await dbContext.Users.AddAsync(
            user,
            cancellationToken);

        await dbContext.SaveChangesAsync(
            cancellationToken);
    }
}