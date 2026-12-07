using Attendance.Application.Dtos;
using Attendance.Application.Exceptions;
using Attendance.Application.Services;
using Attendance.Domain.Entities;
using Attendance.UnitTests.Fakes;
using Microsoft.AspNetCore.Identity;

namespace Attendance.UnitTests;

// AuthenticateAsync with fakes: the user repository is in memory and the token issuer
// returns a fixed token. The stored hash is made with the same PasswordHasher the service uses.
public class AuthenticationServiceTests
{
    private const string UniversityId = "S1234567";
    private const string Password = "correct-password";
    private const string DisplayName = "Test Student";
    private static readonly DateTime CreatedAt = new(2026, 1, 1, 9, 0, 0, DateTimeKind.Utc);

    private static FakeUserRepository NewRepoWithStudent()
    {
        // The user needs the hash in its constructor, so hash first. PasswordHasher
        // does not read the user argument, so null is fine here.
        var hash = new PasswordHasher<AppUser>().HashPassword(null!, Password);
        var repo = new FakeUserRepository
        {
            User = new AppUser(UniversityId, DisplayName, hash, CreatedAt)
        };
        repo.Roles.Add(new Role("Student"));
        return repo;
    }

    private static AuthenticationService NewService(FakeUserRepository repo) =>
        new(repo, new FakeTokenIssuer());

    [Fact]
    public async Task Authenticate_RightPassword_ReturnsTokenNameAndRoles()
    {
        // Arrange
        var service = NewService(NewRepoWithStudent());

        // Act
        var result = await service.AuthenticateAsync(new LoginRequest(UniversityId, Password));

        // Assert
        Assert.Equal(FakeTokenIssuer.Token, result.Token);
        Assert.Equal(FakeTokenIssuer.ExpiresAt, result.ExpiresAt);
        Assert.Equal(DisplayName, result.DisplayName);
        Assert.Equal(new[] { "Student" }, result.Roles);
    }

    [Fact]
    public async Task Authenticate_WrongPassword_ThrowsInvalidCredentials()
    {
        // Arrange
        var service = NewService(NewRepoWithStudent());

        // Act + Assert
        await Assert.ThrowsAsync<InvalidCredentialsException>(
            () => service.AuthenticateAsync(new LoginRequest(UniversityId, "wrong-password")));
    }

    [Fact]
    public async Task Authenticate_UnknownUniversityId_ThrowsSameException()
    {
        // Arrange
        var service = NewService(NewRepoWithStudent());

        // Act + Assert
        await Assert.ThrowsAsync<InvalidCredentialsException>(
            () => service.AuthenticateAsync(new LoginRequest("S0000000", Password)));
    }
}
