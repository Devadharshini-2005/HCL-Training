using System.Text;
using Enrollora.Api.Controllers;
using Enrollora.Api.Data;
using Enrollora.Api.Models;
using Enrollora.Api.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.IdentityModel.Tokens;

namespace Enrollora.Tests.Infrastructure;

public sealed class EnrolloraApiFactory : WebApplicationFactory<AuthController>
{
    private const string JwtKey = "integration-test-key-that-is-long-enough-2026";
    private const string JwtIssuer = "Enrollora.Api.Tests";
    private const string JwtAudience = "Enrollora.Tests";
    private readonly SqliteConnection connection = new("Data Source=:memory:");

    public EnrolloraApiFactory()
    {
        connection.Open();
        using var context = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(connection, sqlite => sqlite.MigrationsAssembly(typeof(EnrolloraApiFactory).Assembly.FullName))
            .Options);
        context.Database.EnsureCreated();
    }

    public async Task<int> SeedApprovedStudentAsync(string email, string password)
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
        var student = new Student
        {
            Name = "Approved Student",
            Email = email,
            PasswordHash = hasher.Hash(password),
            Department = "Computer Science",
            Age = 21,
            CGPA = 0m,
            Status = StudentStatus.Approved
        };

        db.Students.Add(student);
        await db.SaveChangesAsync();
        return student.StudentId;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = "Data Source=:memory:",
                ["Jwt:Key"] = JwtKey,
                ["Jwt:Issuer"] = JwtIssuer,
                ["Jwt:Audience"] = JwtAudience,
                ["Jwt:ExpiryMinutes"] = "120",
                ["SeedAdmin:Name"] = "Integration Administrator",
                ["SeedAdmin:Email"] = "admin@integration.test",
                ["SeedAdmin:Password"] = "Admin@123"
            });
        });

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<IDbContextOptionsConfiguration<ApplicationDbContext>>();
            services.RemoveAll<ApplicationDbContext>();
            services.RemoveAll<DbContextOptions<ApplicationDbContext>>();
            services.AddSingleton(connection);
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlite(connection, sqlite =>
                        sqlite.MigrationsAssembly(typeof(EnrolloraApiFactory).Assembly.FullName))
                    .ConfigureWarnings(warnings =>
                        warnings.Ignore(RelationalEventId.PendingModelChangesWarning)));
            services.PostConfigure<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme, options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = JwtIssuer,
                    ValidAudience = JwtAudience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtKey)),
                    ClockSkew = TimeSpan.Zero
                };
            });
        });
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            connection.Dispose();
        }

        base.Dispose(disposing);
    }
}
