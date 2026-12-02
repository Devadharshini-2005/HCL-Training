using Enrollora.Api.Models;
using Enrollora.Api.Repositories;
using Enrollora.Tests.Data;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Enrollora.Tests.Repositories;

public sealed class RepositorySqliteTests
{
    [Fact]
    public async Task Repository_CreatesAndRetrievesStudent()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var repository = new Repository<Student>(database.Context);
        var student = CreateStudent();

        await repository.AddAsync(student);
        await repository.SaveChangesAsync();
        var result = await repository.GetByIdAsync(student.StudentId);

        Assert.NotEqual(0, student.StudentId);
        Assert.NotNull(result);
        Assert.Equal(student.Email, result.Email);
    }

    [Fact]
    public async Task Repository_QueriesWithoutTrackingAndWithTracking()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var repository = new Repository<Student>(database.Context);
        await repository.AddAsync(CreateStudent());
        await repository.SaveChangesAsync();
        database.Context.ChangeTracker.Clear();

        var noTrackingStudent = await repository.Query().SingleAsync();
        var trackingStudent = await repository.Query(tracking: true).SingleAsync();

        Assert.Equal(EntityState.Detached, database.Context.Entry(noTrackingStudent).State);
        Assert.True(database.Context.Entry(trackingStudent).State == EntityState.Unchanged);
    }

    [Fact]
    public async Task Repository_UpdatesAndRemovesStudent()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var repository = new Repository<Student>(database.Context);
        var student = CreateStudent();
        await repository.AddAsync(student);
        await repository.SaveChangesAsync();

        student.Name = "Updated Student";
        repository.Update(student);
        await repository.SaveChangesAsync();
        database.Context.ChangeTracker.Clear();
        var updated = await repository.GetByIdAsync(student.StudentId);
        Assert.Equal("Updated Student", updated!.Name);

        repository.Remove(updated);
        await repository.SaveChangesAsync();
        Assert.Null(await repository.GetByIdAsync(student.StudentId));
    }

    [Fact]
    public async Task Repository_LoadsEnrollmentStudentAndCourseRelationships()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var student = CreateStudent();
        var course = CreateCourse();
        database.Context.AddRange(student, course);
        await database.Context.SaveChangesAsync();
        var enrollment = new Enrollment { StudentId = student.StudentId, CourseId = course.CourseId };
        await new Repository<Enrollment>(database.Context).AddAsync(enrollment);
        await database.Context.SaveChangesAsync();
        database.Context.ChangeTracker.Clear();

        var result = await new Repository<Enrollment>(database.Context)
            .Query()
            .Include(x => x.Student)
            .Include(x => x.Course)
            .SingleAsync();

        Assert.Equal(student.Email, result.Student.Email);
        Assert.Equal(course.CourseName, result.Course.CourseName);
    }

    [Fact]
    public async Task Repository_LoadsCancellationRequestRelationships()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var student = CreateStudent();
        var course = CreateCourse();
        database.Context.AddRange(student, course);
        await database.Context.SaveChangesAsync();
        var enrollment = new Enrollment { StudentId = student.StudentId, CourseId = course.CourseId };
        database.Context.Enrollments.Add(enrollment);
        await database.Context.SaveChangesAsync();
        database.Context.CancellationRequests.Add(new CancellationRequest
        {
            EnrollmentId = enrollment.EnrollmentId,
            StudentId = student.StudentId,
            Reason = "Schedule conflict"
        });
        await database.Context.SaveChangesAsync();
        database.Context.ChangeTracker.Clear();

        var result = await new Repository<CancellationRequest>(database.Context)
            .Query()
            .Include(x => x.Student)
            .Include(x => x.Enrollment)
            .ThenInclude(x => x.Course)
            .SingleAsync();

        Assert.Equal(student.Email, result.Student.Email);
        Assert.Equal(course.CourseName, result.Enrollment.Course.CourseName);
    }

    [Fact]
    public async Task Repository_RejectsDeletingStudentReferencedByEnrollment()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var student = CreateStudent();
        var course = CreateCourse();
        database.Context.AddRange(student, course);
        await database.Context.SaveChangesAsync();
        database.Context.Enrollments.Add(new Enrollment { StudentId = student.StudentId, CourseId = course.CourseId });
        await database.Context.SaveChangesAsync();
        database.Context.ChangeTracker.Clear();

        var repository = new Repository<Student>(database.Context);
        repository.Remove((await repository.GetByIdAsync(student.StudentId))!);

        await Assert.ThrowsAsync<DbUpdateException>(() => repository.SaveChangesAsync());
    }

    [Fact]
    public async Task Repository_RejectsDeletingCourseReferencedByEnrollment()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var student = CreateStudent();
        var course = CreateCourse();
        database.Context.AddRange(student, course);
        await database.Context.SaveChangesAsync();
        database.Context.Enrollments.Add(new Enrollment { StudentId = student.StudentId, CourseId = course.CourseId });
        await database.Context.SaveChangesAsync();
        database.Context.ChangeTracker.Clear();

        var repository = new Repository<Course>(database.Context);
        repository.Remove((await repository.GetByIdAsync(course.CourseId))!);

        await Assert.ThrowsAsync<DbUpdateException>(() => repository.SaveChangesAsync());
    }

    [Fact]
    public async Task Database_RejectsDuplicateStudentEmail()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var firstStudent = CreateStudent();
        var duplicateStudent = CreateStudent();
        duplicateStudent.Email = firstStudent.Email;
        database.Context.Students.AddRange(firstStudent, duplicateStudent);

        await Assert.ThrowsAsync<DbUpdateException>(() => database.Context.SaveChangesAsync());
    }

    [Fact]
    public async Task Database_RejectsDuplicateAdminEmail()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        database.Context.AdminUsers.AddRange(
            new AdminUser { Name = "Admin 1", Email = "admin@example.com", PasswordHash = "hash" },
            new AdminUser { Name = "Admin 2", Email = "admin@example.com", PasswordHash = "hash" });

        await Assert.ThrowsAsync<DbUpdateException>(() => database.Context.SaveChangesAsync());
    }

    [Theory]
    [InlineData(16, 0.0)]
    [InlineData(61, 0.0)]
    [InlineData(21, -0.1)]
    [InlineData(21, 10.1)]
    public async Task Database_RejectsInvalidStudentCheckConstraintValues(int age, double cgpa)
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        database.Context.Students.Add(new Student
        {
            Name = "Invalid Student",
            Email = $"student-{Guid.NewGuid():N}@example.com",
            PasswordHash = "hash",
            Department = "Computer Science",
            Age = age,
            CGPA = (decimal)cgpa
        });

        await Assert.ThrowsAsync<DbUpdateException>(() => database.Context.SaveChangesAsync());
    }

    [Theory]
    [InlineData(0, 100)]
    [InlineData(10, -1)]
    public async Task Database_RejectsInvalidCourseCheckConstraintValues(int capacity, decimal fees)
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        database.Context.Courses.Add(new Course
        {
            CourseName = "Invalid Course",
            Duration = "12 weeks",
            Capacity = capacity,
            Fees = fees
        });

        await Assert.ThrowsAsync<DbUpdateException>(() => database.Context.SaveChangesAsync());
    }

    [Fact]
    public async Task Database_RejectsEnrollmentWithMissingForeignKeys()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        database.Context.Enrollments.Add(new Enrollment { StudentId = 999, CourseId = 999 });

        await Assert.ThrowsAsync<DbUpdateException>(() => database.Context.SaveChangesAsync());
    }

    [Fact]
    public async Task Database_RejectsCancellationRequestWithMissingEnrollment()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var student = CreateStudent();
        database.Context.Students.Add(student);
        await database.Context.SaveChangesAsync();
        database.Context.CancellationRequests.Add(new CancellationRequest
        {
            StudentId = student.StudentId,
            EnrollmentId = 999,
            Reason = "Missing enrollment"
        });

        await Assert.ThrowsAsync<DbUpdateException>(() => database.Context.SaveChangesAsync());
    }

    [Fact]
    public async Task Database_RejectsCancellationRequestWithMissingStudent()
    {
        await using var database = await SqliteTestDatabase.CreateAsync();
        var student = CreateStudent();
        var course = CreateCourse();
        database.Context.AddRange(student, course);
        await database.Context.SaveChangesAsync();
        var enrollment = new Enrollment { StudentId = student.StudentId, CourseId = course.CourseId };
        database.Context.Enrollments.Add(enrollment);
        await database.Context.SaveChangesAsync();
        database.Context.CancellationRequests.Add(new CancellationRequest
        {
            StudentId = 999,
            EnrollmentId = enrollment.EnrollmentId,
            Reason = "Missing student"
        });

        await Assert.ThrowsAsync<DbUpdateException>(() => database.Context.SaveChangesAsync());
    }

    private static Student CreateStudent() => new()
    {
        Name = "Test Student",
        Email = $"student-{Guid.NewGuid():N}@example.com",
        PasswordHash = "hash",
        Department = "Computer Science",
        Age = 21,
        CGPA = 0m,
        Status = StudentStatus.Approved
    };

    private static Course CreateCourse() => new()
    {
        CourseName = "C# Fundamentals",
        Duration = "12 weeks",
        Fees = 499.99m,
        Capacity = 30
    };
}
