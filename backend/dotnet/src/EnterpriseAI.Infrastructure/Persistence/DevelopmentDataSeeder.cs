using EnterpriseAI.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseAI.Infrastructure.Persistence;

public static class DevelopmentDataSeeder
{
    public static async Task SeedAsync(
        AppDbContext dbContext,
        CancellationToken cancellationToken = default)
    {
        if (await dbContext.Users.AnyAsync(cancellationToken))
        {
            return;
        }

        // var user = User.Create(
        //     "developer@example.com",
        //     "Development User");

        // await dbContext.Users.AddAsync(
        //     user,
        //     cancellationToken);

        // await dbContext.SaveChangesAsync(
        //     cancellationToken);
    }
}