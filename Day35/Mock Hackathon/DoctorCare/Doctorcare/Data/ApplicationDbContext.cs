using DoctorCare.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace DoctorCare.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<Specialty> Specialties => Set<Specialty>();
    public DbSet<Availability> Availabilities => Set<Availability>();
    public DbSet<Appointment> Appointments => Set<Appointment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Patient>().HasIndex(p => p.Email).IsUnique();
        modelBuilder.Entity<Doctor>().HasIndex(d => d.Email).IsUnique();
        modelBuilder.Entity<Specialty>().HasIndex(s => s.Name).IsUnique();

        modelBuilder.Entity<Doctor>()
            .HasOne(d => d.Specialty).WithMany(s => s.Doctors)
            .HasForeignKey(d => d.SpecialtyId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Availability>()
            .HasOne(a => a.Doctor).WithMany(d => d.Availabilities)
            .HasForeignKey(a => a.DoctorId).OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.Patient).WithMany(p => p.Appointments)
            .HasForeignKey(a => a.PatientId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.Doctor).WithMany(d => d.Appointments)
            .HasForeignKey(a => a.DoctorId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.Availability).WithMany()
            .HasForeignKey(a => a.AvailabilityId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Availability>().HasIndex(a => new { a.DoctorId, a.SlotStart, a.SlotEnd }).IsUnique();
    }
}
