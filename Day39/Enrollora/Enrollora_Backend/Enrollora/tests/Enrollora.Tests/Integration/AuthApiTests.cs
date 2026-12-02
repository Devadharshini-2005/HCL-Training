using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Enrollora.Api.DTOs;
using Enrollora.Tests.Infrastructure;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Enrollora.Tests.Integration;

public sealed class AuthApiTests(EnrolloraApiFactory factory)
    : IClassFixture<EnrolloraApiFactory>
{
    [Fact]
    public async Task Register_WithValidRequest_ReturnsCreatedAndPersistsStudent()
    {
        using var client = CreateClient();
        var email = $"student-{Guid.NewGuid():N}@example.com";
        var request = new RegisterStudentRequest
        {
            Name = "Integration Student",
            Email = email,
            Password = "Password123!",
            Department = "Computer Science",
            Age = 21,
            CGPA = 0m
        };

        var response = await client.PostAsJsonAsync("/api/auth/register", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var message = await response.Content.ReadFromJsonAsync<ApiMessage>();
        Assert.Equal("Registration submitted. Wait for administrator approval.", message!.Message);
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<Enrollora.Api.Data.ApplicationDbContext>();
        Assert.Contains(db.Students, student => student.Email == email.ToLowerInvariant());
    }

    [Fact]
    public async Task Register_WithInvalidModel_ReturnsBadRequest()
    {
        using var client = CreateClient();
        var request = new
        {
            Name = "",
            Email = "not-an-email",
            Password = "short",
            Department = "",
            Age = 16,
            CGPA = 11
        };

        var response = await client.PostAsJsonAsync("/api/auth/register", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Register_WithDuplicateEmail_ReturnsProblemBadRequest()
    {
        using var client = CreateClient();
        var request = new RegisterStudentRequest
        {
            Name = "Duplicate Student",
            Email = $"duplicate-{Guid.NewGuid():N}@example.com",
            Password = "Password123!",
            Department = "Computer Science",
            Age = 21,
            CGPA = 0m
        };
        await client.PostAsJsonAsync("/api/auth/register", request);

        var response = await client.PostAsJsonAsync("/api/auth/register", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal("Operation could not be completed", document.RootElement.GetProperty("title").GetString());
    }

    [Fact]
    public async Task Login_WithSeededAdministrator_ReturnsTokenAndAdministratorRole()
    {
        using var client = CreateClient();
        var request = new LoginRequest
        {
            Email = "admin@integration.test",
            Password = "Admin@123"
        };

        var response = await client.PostAsJsonAsync("/api/auth/login", request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var login = await response.Content.ReadFromJsonAsync<LoginResponse>();
        Assert.NotNull(login);
        Assert.False(string.IsNullOrWhiteSpace(login.Token));
        Assert.Equal("Administrator", login.Role);
        Assert.Equal("admin@integration.test", login.Email);
    }

    [Fact]
    public async Task Login_WithInvalidCredentials_ReturnsUnauthorizedProblem()
    {
        using var client = CreateClient();
        var request = new LoginRequest
        {
            Email = "admin@integration.test",
            Password = "WrongPassword!"
        };

        var response = await client.PostAsJsonAsync("/api/auth/login", request);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal("Unauthorized", document.RootElement.GetProperty("title").GetString());
    }

    [Fact]
    public async Task Login_WithInvalidModel_ReturnsBadRequest()
    {
        using var client = CreateClient();
        var request = new { Email = "invalid-email", Password = "" };

        var response = await client.PostAsJsonAsync("/api/auth/login", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private HttpClient CreateClient() => factory.CreateClient(new WebApplicationFactoryClientOptions
    {
        BaseAddress = new Uri("https://localhost")
    });
}
