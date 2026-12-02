using DoctorCare.Data;
using DoctorCare.DTOs.Auth;
using DoctorCare.Helpers;
using DoctorCare.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace DoctorCare.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(ApplicationDbContext db, JwtTokenGenerator tokenGenerator) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        if (await db.Patients.AnyAsync(p => p.Email == email))
            return Conflict(new { message = "Email already registered." });

        var patient = new Patient
        {
            FullName = request.FullName.Trim(),
            Email = email,
            Phone = request.Phone,
            PasswordHash = Hash(request.Password)
        };

        db.Patients.Add(patient);

        await db.SaveChangesAsync();

        return Ok(new AuthResponse(
            patient.Id,
            patient.FullName,
            patient.Email,
            tokenGenerator.Generate(patient)
        ));
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var patient = await db.Patients.FirstOrDefaultAsync(p => p.Email == email);

        if (patient is null || patient.PasswordHash != Hash(request.Password))
            return Unauthorized(new { message = "Invalid email or password." });

        return Ok(new AuthResponse(
            patient.Id,
            patient.FullName,
            patient.Email,
            tokenGenerator.Generate(patient)
        ));
    }

    private static string Hash(string value)
    {
        // Demo-only password hashing. For real deployments use ASP.NET Identity PasswordHasher.

        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
    }
}