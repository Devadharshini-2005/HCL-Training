using Enrollora.Api.Data;
using Enrollora.Api.DTOs;
using Enrollora.Api.Models;
using Enrollora.Api.Repositories;
using Enrollora.Api.Services;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace Enrollora.Tests.Services;

public sealed class AuthServiceTests
{
    [Fact]
    public async Task RegisterAsync_WithValidRequest_CreatesPendingStudentAndSavesChanges()
    {
        await using var context = CreateContext();
        var students = new Repository<Student>(context);
        var admins = new Repository<AdminUser>(context);
        var hasher = new Mock<IPasswordHasher>();
        var tokens = new Mock<ITokenService>();
        hasher.Setup(x => x.Hash("Password123!")).Returns("hashed-password");
        var service = new AuthService(students, admins, hasher.Object, tokens.Object);
        var request = new RegisterStudentRequest
        {
            Name = "  Alex Student  ",
            Email = "  ALEX@EXAMPLE.COM ",
            Password = "Password123!",
            Department = "  Computer Science  ",
            Age = 21,
            CGPA = 8.75m
        };

        await service.RegisterAsync(request, CancellationToken.None);

        var student = await context.Students.SingleAsync();
        Assert.Equal("Alex Student", student.Name);
        Assert.Equal("alex@example.com", student.Email);
        Assert.Equal("hashed-password", student.PasswordHash);
        Assert.Equal("Computer Science", student.Department);
        Assert.Equal(21, student.Age);
        Assert.Equal(8.75m, student.CGPA);
        Assert.Equal(StudentStatus.Pending, student.Status);
        Assert.InRange(student.RegisteredAt, DateTime.UtcNow.AddMinutes(-1), DateTime.UtcNow);
        hasher.Verify(x => x.Hash("Password123!"), Times.Once);
        tokens.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task RegisterAsync_WhenStudentEmailAlreadyExists_ThrowsAndDoesNotAddStudent()
    {
        await using var context = CreateContext();
        context.Students.Add(new Student { Email = "existing@example.com" });
        await context.SaveChangesAsync();
        var hasher = new Mock<IPasswordHasher>();
        var tokens = new Mock<ITokenService>();
        var service = CreateService(context, hasher, tokens);
        var request = CreateRegistrationRequest(" EXISTING@example.com ");

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.RegisterAsync(request, CancellationToken.None));

        Assert.Equal("An account with this email already exists.", exception.Message);
        Assert.Single(context.Students);
        hasher.Verify(x => x.Hash(It.IsAny<string>()), Times.Never);
        tokens.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task RegisterAsync_WhenAdminEmailAlreadyExists_ThrowsAndDoesNotAddStudent()
    {
        await using var context = CreateContext();
        context.AdminUsers.Add(new AdminUser { Email = "admin@example.com" });
        await context.SaveChangesAsync();
        var hasher = new Mock<IPasswordHasher>();
        var tokens = new Mock<ITokenService>();
        var service = CreateService(context, hasher, tokens);
        var request = CreateRegistrationRequest(" admin@example.com ");

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.RegisterAsync(request, CancellationToken.None));

        Assert.Equal("An account with this email already exists.", exception.Message);
        Assert.Empty(context.Students);
        hasher.Verify(x => x.Hash(It.IsAny<string>()), Times.Never);
        tokens.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task LoginAsync_WithActiveAdminAndValidPassword_ReturnsAdminToken()
    {
        await using var context = CreateContext();
        context.AdminUsers.Add(new AdminUser
        {
            AdminUserId = 7,
            Name = "Admin User",
            Email = "admin@example.com",
            PasswordHash = "admin-hash",
            IsActive = true
        });
        await context.SaveChangesAsync();
        var hasher = new Mock<IPasswordHasher>();
        var tokens = new Mock<ITokenService>();
        var expected = new LoginResponse("admin-token", "Administrator", "Admin User", "admin@example.com", DateTime.UtcNow.AddHours(1));
        hasher.Setup(x => x.Verify("admin-hash", "AdminPassword")).Returns(true);
        tokens.Setup(x => x.CreateToken("7", "Admin User", "admin@example.com", "Administrator"))
            .Returns(expected);
        var service = CreateService(context, hasher, tokens);

        var result = await service.LoginAsync(new LoginRequest
        {
            Email = " ADMIN@EXAMPLE.COM ",
            Password = "AdminPassword"
        }, CancellationToken.None);

        Assert.Same(expected, result);
        tokens.Verify(x => x.CreateToken("7", "Admin User", "admin@example.com", "Administrator"), Times.Once);
    }

    [Fact]
    public async Task LoginAsync_WithApprovedStudentAndValidPassword_ReturnsStudentToken()
    {
        await using var context = CreateContext();
        context.Students.Add(new Student
        {
            StudentId = 12,
            Name = "Student User",
            Email = "student@example.com",
            PasswordHash = "student-hash",
            Status = StudentStatus.Approved
        });
        await context.SaveChangesAsync();
        var hasher = new Mock<IPasswordHasher>();
        var tokens = new Mock<ITokenService>();
        var expected = new LoginResponse("student-token", "Student", "Student User", "student@example.com", DateTime.UtcNow.AddHours(1));
        hasher.Setup(x => x.Verify("student-hash", "StudentPassword")).Returns(true);
        tokens.Setup(x => x.CreateToken("12", "Student User", "student@example.com", "Student"))
            .Returns(expected);
        var service = CreateService(context, hasher, tokens);

        var result = await service.LoginAsync(new LoginRequest
        {
            Email = "student@example.com",
            Password = "StudentPassword"
        }, CancellationToken.None);

        Assert.Same(expected, result);
        tokens.Verify(x => x.CreateToken("12", "Student User", "student@example.com", "Student"), Times.Once);
    }

    [Fact]
    public async Task LoginAsync_WhenEmailDoesNotExist_ThrowsInvalidCredentials()
    {
        await using var context = CreateContext();
        var hasher = new Mock<IPasswordHasher>();
        var tokens = new Mock<ITokenService>();
        var service = CreateService(context, hasher, tokens);

        var exception = await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            service.LoginAsync(new LoginRequest { Email = "missing@example.com", Password = "Password123!" }, CancellationToken.None));

        Assert.Equal("Invalid email or password.", exception.Message);
        hasher.Verify(x => x.Verify(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        tokens.Verify(x => x.CreateToken(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task LoginAsync_WhenAdminPasswordIsInvalid_ThrowsInvalidCredentials()
    {
        await using var context = CreateContext();
        context.AdminUsers.Add(new AdminUser { Email = "admin@example.com", PasswordHash = "admin-hash", IsActive = true });
        await context.SaveChangesAsync();
        var hasher = new Mock<IPasswordHasher>();
        var tokens = new Mock<ITokenService>();
        hasher.Setup(x => x.Verify("admin-hash", "wrong-password")).Returns(false);
        var service = CreateService(context, hasher, tokens);

        var exception = await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            service.LoginAsync(new LoginRequest { Email = "admin@example.com", Password = "wrong-password" }, CancellationToken.None));

        Assert.Equal("Invalid email or password.", exception.Message);
        tokens.Verify(x => x.CreateToken(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task LoginAsync_WhenAdminIsInactive_ThrowsInvalidCredentialsWithoutVerifyingPassword()
    {
        await using var context = CreateContext();
        context.AdminUsers.Add(new AdminUser { Email = "admin@example.com", PasswordHash = "admin-hash", IsActive = false });
        await context.SaveChangesAsync();
        var hasher = new Mock<IPasswordHasher>();
        var tokens = new Mock<ITokenService>();
        var service = CreateService(context, hasher, tokens);

        var exception = await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            service.LoginAsync(new LoginRequest { Email = "admin@example.com", Password = "AdminPassword" }, CancellationToken.None));

        Assert.Equal("Invalid email or password.", exception.Message);
        hasher.Verify(x => x.Verify(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        tokens.Verify(x => x.CreateToken(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task LoginAsync_WhenStudentIsPending_ThrowsPendingApprovalMessage()
    {
        await using var context = CreateContext();
        context.Students.Add(new Student { Email = "student@example.com", PasswordHash = "student-hash", Status = StudentStatus.Pending });
        await context.SaveChangesAsync();
        var hasher = new Mock<IPasswordHasher>();
        var tokens = new Mock<ITokenService>();
        hasher.Setup(x => x.Verify("student-hash", "StudentPassword")).Returns(true);
        var service = CreateService(context, hasher, tokens);

        var exception = await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            service.LoginAsync(new LoginRequest { Email = "student@example.com", Password = "StudentPassword" }, CancellationToken.None));

        Assert.Equal("Your account is pending administrator approval.", exception.Message);
        tokens.Verify(x => x.CreateToken(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task LoginAsync_WhenStudentIsRejected_ThrowsRejectedRegistrationMessage()
    {
        await using var context = CreateContext();
        context.Students.Add(new Student { Email = "student@example.com", PasswordHash = "student-hash", Status = StudentStatus.Rejected });
        await context.SaveChangesAsync();
        var hasher = new Mock<IPasswordHasher>();
        var tokens = new Mock<ITokenService>();
        hasher.Setup(x => x.Verify("student-hash", "StudentPassword")).Returns(true);
        var service = CreateService(context, hasher, tokens);

        var exception = await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            service.LoginAsync(new LoginRequest { Email = "student@example.com", Password = "StudentPassword" }, CancellationToken.None));

        Assert.Equal("Your registration was rejected. Contact the administrator.", exception.Message);
        tokens.Verify(x => x.CreateToken(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    private static AuthService CreateService(
        ApplicationDbContext context,
        Mock<IPasswordHasher> hasher,
        Mock<ITokenService> tokens) =>
        new(
            new Repository<Student>(context),
            new Repository<AdminUser>(context),
            hasher.Object,
            tokens.Object);

    private static ApplicationDbContext CreateContext() =>
        new(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);

    private static RegisterStudentRequest CreateRegistrationRequest(string email) => new()
    {
        Name = "Student User",
        Email = email,
        Password = "Password123!",
        Department = "Computer Science",
        Age = 21,
        CGPA = 8.5m
    };
}
