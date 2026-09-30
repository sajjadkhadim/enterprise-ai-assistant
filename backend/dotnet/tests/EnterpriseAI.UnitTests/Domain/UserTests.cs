using EnterpriseAI.Domain.Entities;

namespace EnterpriseAI.UnitTests.Domain;

public class UserTests
{
    [Fact]
    public void Create_ShouldCreateActiveUser()
    {
        var user = User.Create(
            "  USER@EXAMPLE.COM  ",
            " Sajjad ",
            "hashed-password");

        Assert.NotEqual(Guid.Empty, user.Id);
        Assert.Equal("user@example.com", user.Email);
        Assert.Equal("Sajjad", user.DisplayName);
        Assert.True(user.IsActive);
    }

    [Fact]
    public void Create_ShouldRejectEmptyEmail()
    {
        var action = () => User.Create(
            "",
            "Sajjad",
            "hashed-password");

        Assert.Throws<ArgumentException>(action);
    }

    [Fact]
    public void Deactivate_ShouldDeactivateUser()
    {
        var user = User.Create(
            "user@example.com",
            "Sajjad",
            "hashed-password");

        user.Deactivate();

        Assert.False(user.IsActive);
    }
}