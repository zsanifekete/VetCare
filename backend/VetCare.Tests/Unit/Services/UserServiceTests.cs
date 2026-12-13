
using Microsoft.AspNetCore.Identity;
using Moq;
using VetCare.API.Services;
using VetCare.Infrastructure.Identity;

namespace VetCare.Tests.Unit.Services;

public class UserServiceTests
{
    private readonly Mock<UserManager<ApplicationUser>> _userManagerMock;
    private readonly UserService _userService;

    public UserServiceTests()
    {
        var store = new Mock<IUserStore<ApplicationUser>>();

        _userManagerMock = new Mock<UserManager<ApplicationUser>>(
            store.Object,
            null!,
            null!,
            null!,
            null!,
            null!,
            null!,
            null!,
            null!);

        _userService = new UserService(_userManagerMock.Object);
    }


    [Fact]
    public async Task GetCurrentUserProfileAsync_WhenUserDoesNotExist_ReturnsNull()
    {
        // Arrange
        var userId = "non-existing-user";

        _userManagerMock
            .Setup(manager => manager.FindByIdAsync(userId))
            .ReturnsAsync((ApplicationUser?)null);

        // Act
        var result = await _userService.GetCurrentUserProfileAsync(userId);

        // Assert
        Assert.Null(result);

        _userManagerMock.Verify(
            manager => manager.FindByIdAsync(userId),
            Times.Once);
    }


    [Fact]
    public async Task GetCurrentUserProfileAsync_WhenUserExists_ReturnsUserProfile()
    {
        // Arrange
        var userId = "test-user-123";

        var user = new ApplicationUser
        {
            Id = userId,
            FirstName = "Test",
            LastName = "User",
            Email = "test@example.com",
            IsActive = true,
            CreatedAt = new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc)
        };

        var roles = new List<string> { "PetOwner" };

        _userManagerMock
            .Setup(manager => manager.FindByIdAsync(userId))
            .ReturnsAsync(user);

        _userManagerMock
            .Setup(manager => manager.GetRolesAsync(user))
            .ReturnsAsync(roles);

        // Act
        var result = await _userService.GetCurrentUserProfileAsync(userId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(user.Id, result.Id);
        Assert.Equal(user.FirstName, result.FirstName);
        Assert.Equal(user.LastName, result.LastName);
        Assert.Equal(user.Email, result.Email);
        Assert.Equal(roles, result.Roles);
        Assert.Equal(user.IsActive, result.IsActive);
        Assert.Equal(user.CreatedAt, result.CreatedAt);

        _userManagerMock.Verify(
            manager => manager.FindByIdAsync(userId),
            Times.Once);

        _userManagerMock.Verify(
            manager => manager.GetRolesAsync(user),
            Times.Once);
    }


}
