using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Enrollora.Api.DTOs;
using Enrollora.Tests.Infrastructure;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Enrollora.Tests.Integration;

public sealed class ProtectedApiTests(EnrolloraApiFactory factory)
    : IClassFixture<EnrolloraApiFactory>
{
    [Fact]
    public async Task GetCourses_WithoutAuthentication_ReturnsUnauthorized()
    {
        using var client = CreateClient();

        var response = await client.GetAsync("/api/courses");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetCourses_WithAdministratorToken_ReturnsPagedResult()
    {
        using var client = CreateClient();
        await SetAdministratorAuthorizationAsync(client);

        var response = await client.GetAsync("/api/courses");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<PagedResult<CourseResponse>>();
        Assert.NotNull(result);
        Assert.NotNull(result.Items);
    }

    [Fact]
    public async Task CreateCourse_WithInvalidModel_ReturnsBadRequest()
    {
        using var client = CreateClient();
        await SetAdministratorAuthorizationAsync(client);
        var request = new
        {
            CourseName = "Invalid Course",
            Duration = "12 weeks",
            Fees = 100,
            Capacity = 0,
            IsActive = true
        };

        var response = await client.PostAsJsonAsync("/api/courses", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetMissingCourse_WithAdministratorToken_ReturnsNotFoundProblem()
    {
        using var client = CreateClient();
        await SetAdministratorAuthorizationAsync(client);

        var response = await client.GetAsync("/api/courses/999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task GetDashboard_WithAdministratorToken_ReturnsSummary()
    {
        using var client = CreateClient();
        await SetAdministratorAuthorizationAsync(client);

        var response = await client.GetAsync("/api/dashboard/summary");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var summary = await response.Content.ReadFromJsonAsync<DashboardSummary>();
        Assert.NotNull(summary);
        Assert.True(summary.TotalStudents >= 1);
    }

    [Fact]
    public async Task GetStudents_WithStudentToken_ReturnsForbidden()
    {
        using var client = CreateClient();
        var email = $"approved-{Guid.NewGuid():N}@example.com";
        await factory.SeedApprovedStudentAsync(email, "Student@123");
        await SetStudentAuthorizationAsync(client, email, "Student@123");

        var response = await client.GetAsync("/api/students");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task GetStudentMe_WithStudentToken_ReturnsCurrentStudent()
    {
        using var client = CreateClient();
        var email = $"me-{Guid.NewGuid():N}@example.com";
        await factory.SeedApprovedStudentAsync(email, "Student@123");
        await SetStudentAuthorizationAsync(client, email, "Student@123");

        var response = await client.GetAsync("/api/students/me");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var student = await response.Content.ReadFromJsonAsync<StudentResponse>();
        Assert.Equal(email, student!.Email);
    }

    [Fact]
    public async Task GetDashboard_WithStudentToken_ReturnsForbidden()
    {
        using var client = CreateClient();
        var email = $"dashboard-{Guid.NewGuid():N}@example.com";
        await factory.SeedApprovedStudentAsync(email, "Student@123");
        await SetStudentAuthorizationAsync(client, email, "Student@123");

        var response = await client.GetAsync("/api/dashboard/summary");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    private async Task SetAdministratorAuthorizationAsync(HttpClient client)
    {
        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest
        {
            Email = "admin@integration.test",
            Password = "Admin@123"
        });
        response.EnsureSuccessStatusCode();
        var login = await response.Content.ReadFromJsonAsync<LoginResponse>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", login!.Token);
    }

    private async Task SetStudentAuthorizationAsync(HttpClient client, string email, string password)
    {
        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest
        {
            Email = email,
            Password = password
        });
        response.EnsureSuccessStatusCode();
        var login = await response.Content.ReadFromJsonAsync<LoginResponse>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", login!.Token);
    }

    private HttpClient CreateClient() => factory.CreateClient(new WebApplicationFactoryClientOptions
    {
        BaseAddress = new Uri("https://localhost")
    });
}
