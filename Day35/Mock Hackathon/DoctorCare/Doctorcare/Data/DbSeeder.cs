using DoctorCare.Models;
using DoctorCare.Models.Enums;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace DoctorCare.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(ApplicationDbContext db)
    {
        // Seed Specialties
        if (!await db.Specialties.AnyAsync())
        {
            db.Specialties.AddRange(
                new Specialty { Name = "Cardiology", Description = "Heart and cardiovascular care" },
                new Specialty { Name = "Dermatology", Description = "Skin care" },
                new Specialty { Name = "General Medicine", Description = "Primary care" },
                new Specialty { Name = "Orthopedics", Description = "Bones and joints" }
            );

            await db.SaveChangesAsync();
        }

        // Seed Admin
        const string adminEmail = "admin@doctorcare.com";

        var adminExists = await db.Patients.AnyAsync(p => p.Email == adminEmail);

        if (!adminExists)
        {
            var admin = new Patient
            {
                FullName = "DoctorCare Admin",
                Email = adminEmail,
                Phone = "9999999999",
                PasswordHash = HashPassword("Admin@123"),
                Role = UserRole.Admin
            };

            db.Patients.Add(admin);
            await db.SaveChangesAsync();
        }
    }

    private static string HashPassword(string password)
    {
        return Convert.ToHexString(
            SHA256.HashData(Encoding.UTF8.GetBytes(password)));
    }
}




