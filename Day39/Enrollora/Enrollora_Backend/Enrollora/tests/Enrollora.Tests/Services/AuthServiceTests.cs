using System.Collections;
using System.Linq.Expressions;
using Enrollora.Api.DTOs;
using Enrollora.Api.Models;
using Enrollora.Api.Repositories;
using Enrollora.Api.Services;
using Microsoft.EntityFrameworkCore.Query;
using Moq;
using Xunit;

namespace Enrollora.Tests.Services;

public sealed class AuthServiceTests
{
    [Fact]
    public async Task RegisterAsync_WithValidRequest_AddsPendingStudentAndSavesChanges()
    {
        var students = new Mock<IRepository<Student>>();
        var admins = new Mock<IRepository<AdminUser>>();
        var hasher = new Mock<IPasswordHasher>();
        var tokens = new Mock<ITokenService>();
        Student? addedStudent = null;
        SetupQueries(students, admins);
        hasher.Setup(x => x.Hash("Password123!")).Returns("hashed-password");
        students.Setup(x => x.AddAsync(It.IsAny<Student>(), It.IsAny<CancellationToken>()))
            .Callback<Student, CancellationToken>((student, _) => addedStudent = student)
            .Returns(Task.CompletedTask);
        students.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        var service = CreateService(students, admins, hasher, tokens);
        var request = CreateRegistrationRequest();

        await service.RegisterAsync(request, CancellationToken.None);

        Assert.NotNull(addedStudent);
        Assert.Equal("student@example.com", addedStudent.Email);
        Assert.Equal("hashed-password", addedStudent.PasswordHash);
        Assert.Equal(StudentStatus.Pending, addedStudent.Status);
        students.Verify(x => x.AddAsync(It.IsAny<Student>(), It.IsAny<CancellationToken>()), Times.Once);
        students.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        tokens.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task RegisterAsync_TrimsAndNormalizesRequestValues()
    {
        var students = new Mock<IRepository<Student>>();
        var admins = new Mock<IRepository<AdminUser>>();
        var hasher = new Mock<IPasswordHasher>();
        var tokens = new Mock<ITokenService>();
        Student? addedStudent = null;
        SetupQueries(students, admins);
        hasher.Setup(x => x.Hash("Password123!")).Returns("hash");
        students.Setup(x => x.AddAsync(It.IsAny<Student>(), It.IsAny<CancellationToken>()))
            .Callback<Student, CancellationToken>((student, _) => addedStudent = student)
            .Returns(Task.CompletedTask);
        students.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        var service = CreateService(students, admins, hasher, tokens);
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

        Assert.NotNull(addedStudent);
        Assert.Equal("Alex Student", addedStudent.Name);
        Assert.Equal("alex@example.com", addedStudent.Email);
        Assert.Equal("Computer Science", addedStudent.Department);
        Assert.Equal(21, addedStudent.Age);
        Assert.Equal(8.75m, addedStudent.CGPA);
        hasher.Verify(x => x.Hash("Password123!"), Times.Once);
    }

    [Fact]
    public async Task RegisterAsync_WhenStudentEmailExists_ThrowsDuplicateEmailException()
    {
        var students = new Mock<IRepository<Student>>();
        var admins = new Mock<IRepository<AdminUser>>();
        var hasher = new Mock<IPasswordHasher>();
        var tokens = new Mock<ITokenService>();
        SetupQueries(students, admins, new[] { new Student { Email = "student@example.com" } });
        var service = CreateService(students, admins, hasher, tokens);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.RegisterAsync(CreateRegistrationRequest(), CancellationToken.None));

        Assert.Equal("An account with this email already exists.", exception.Message);
        hasher.Verify(x => x.Hash(It.IsAny<string>()), Times.Never);
        students.Verify(x => x.AddAsync(It.IsAny<Student>(), It.IsAny<CancellationToken>()), Times.Never);
        students.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task RegisterAsync_WhenAdminEmailExists_ThrowsDuplicateEmailException()
    {
        var students = new Mock<IRepository<Student>>();
        var admins = new Mock<IRepository<AdminUser>>();
        var hasher = new Mock<IPasswordHasher>();
        var tokens = new Mock<ITokenService>();
        SetupQueries(students, admins, adminsData: new[] { new AdminUser { Email = "student@example.com" } });
        var service = CreateService(students, admins, hasher, tokens);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.RegisterAsync(CreateRegistrationRequest(), CancellationToken.None));

        Assert.Equal("An account with this email already exists.", exception.Message);
        hasher.Verify(x => x.Hash(It.IsAny<string>()), Times.Never);
        students.Verify(x => x.AddAsync(It.IsAny<Student>(), It.IsAny<CancellationToken>()), Times.Never);
        students.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task RegisterAsync_WhenPasswordHashingFails_PropagatesException()
    {
        var students = new Mock<IRepository<Student>>();
        var admins = new Mock<IRepository<AdminUser>>();
        var hasher = new Mock<IPasswordHasher>();
        var tokens = new Mock<ITokenService>();
        SetupQueries(students, admins);
        hasher.Setup(x => x.Hash(It.IsAny<string>())).Throws(new InvalidOperationException("hash failure"));
        var service = CreateService(students, admins, hasher, tokens);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.RegisterAsync(CreateRegistrationRequest(), CancellationToken.None));

        Assert.Equal("hash failure", exception.Message);
        students.Verify(x => x.AddAsync(It.IsAny<Student>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task RegisterAsync_WhenAddingStudentFails_PropagatesException()
    {
        var students = new Mock<IRepository<Student>>();
        var admins = new Mock<IRepository<AdminUser>>();
        var hasher = new Mock<IPasswordHasher>();
        var tokens = new Mock<ITokenService>();
        SetupQueries(students, admins);
        hasher.Setup(x => x.Hash(It.IsAny<string>())).Returns("hash");
        students.Setup(x => x.AddAsync(It.IsAny<Student>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("add failure"));
        var service = CreateService(students, admins, hasher, tokens);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.RegisterAsync(CreateRegistrationRequest(), CancellationToken.None));

        Assert.Equal("add failure", exception.Message);
        students.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task RegisterAsync_WhenSavingStudentFails_PropagatesException()
    {
        var students = new Mock<IRepository<Student>>();
        var admins = new Mock<IRepository<AdminUser>>();
        var hasher = new Mock<IPasswordHasher>();
        var tokens = new Mock<ITokenService>();
        SetupQueries(students, admins);
        hasher.Setup(x => x.Hash(It.IsAny<string>())).Returns("hash");
        students.Setup(x => x.AddAsync(It.IsAny<Student>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        students.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("save failure"));
        var service = CreateService(students, admins, hasher, tokens);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.RegisterAsync(CreateRegistrationRequest(), CancellationToken.None));

        Assert.Equal("save failure", exception.Message);
        students.Verify(x => x.AddAsync(It.IsAny<Student>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task LoginAsync_WithActiveAdminAndValidPassword_ReturnsAdministratorToken()
    {
        var students = new Mock<IRepository<Student>>();
        var admins = new Mock<IRepository<AdminUser>>();
        var hasher = new Mock<IPasswordHasher>();
        var tokens = new Mock<ITokenService>();
        var admin = new AdminUser { AdminUserId = 7, Name = "Admin", Email = "admin@example.com", PasswordHash = "hash", IsActive = true };
        SetupQueries(students, admins, adminsData: new[] { admin });
        hasher.Setup(x => x.Verify("hash", "Password123!")).Returns(true);
        var expected = new LoginResponse("token", "Administrator", "Admin", admin.Email, DateTime.UtcNow);
        tokens.Setup(x => x.CreateToken("7", "Admin", admin.Email, "Administrator")).Returns(expected);
        var service = CreateService(students, admins, hasher, tokens);

        var result = await service.LoginAsync(new LoginRequest { Email = " ADMIN@EXAMPLE.COM ", Password = "Password123!" }, CancellationToken.None);

        Assert.Same(expected, result);
        tokens.Verify(x => x.CreateToken("7", "Admin", admin.Email, "Administrator"), Times.Once);
        students.Verify(x => x.Query(false), Times.Never);
    }

    [Fact]
    public async Task LoginAsync_WithApprovedStudentAndValidPassword_ReturnsStudentToken()
    {
        var students = new Mock<IRepository<Student>>();
        var admins = new Mock<IRepository<AdminUser>>();
        var hasher = new Mock<IPasswordHasher>();
        var tokens = new Mock<ITokenService>();
        var student = new Student { StudentId = 12, Name = "Student", Email = "student@example.com", PasswordHash = "hash", Status = StudentStatus.Approved };
        SetupQueries(students, admins, new[] { student });
        hasher.Setup(x => x.Verify("hash", "Password123!")).Returns(true);
        var expected = new LoginResponse("token", "Student", "Student", student.Email, DateTime.UtcNow);
        tokens.Setup(x => x.CreateToken("12", "Student", student.Email, "Student")).Returns(expected);
        var service = CreateService(students, admins, hasher, tokens);

        var result = await service.LoginAsync(new LoginRequest { Email = student.Email, Password = "Password123!" }, CancellationToken.None);

        Assert.Same(expected, result);
        tokens.Verify(x => x.CreateToken("12", "Student", student.Email, "Student"), Times.Once);
    }

    [Fact]
    public async Task LoginAsync_WhenAccountDoesNotExist_ThrowsInvalidCredentials()
    {
        var students = new Mock<IRepository<Student>>();
        var admins = new Mock<IRepository<AdminUser>>();
        var hasher = new Mock<IPasswordHasher>();
        var tokens = new Mock<ITokenService>();
        SetupQueries(students, admins);
        var service = CreateService(students, admins, hasher, tokens);

        var exception = await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            service.LoginAsync(new LoginRequest { Email = "missing@example.com", Password = "Password123!" }, CancellationToken.None));

        Assert.Equal("Invalid email or password.", exception.Message);
        hasher.Verify(x => x.Verify(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        tokens.Verify(x => x.CreateToken(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task LoginAsync_WhenAdminPasswordIsInvalid_ThrowsInvalidCredentials()
    {
        var students = new Mock<IRepository<Student>>();
        var admins = new Mock<IRepository<AdminUser>>();
        var hasher = new Mock<IPasswordHasher>();
        var tokens = new Mock<ITokenService>();
        SetupQueries(students, admins, adminsData: new[] { new AdminUser { Email = "admin@example.com", PasswordHash = "hash", IsActive = true } });
        hasher.Setup(x => x.Verify("hash", "wrong-password")).Returns(false);
        var service = CreateService(students, admins, hasher, tokens);

        var exception = await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            service.LoginAsync(new LoginRequest { Email = "admin@example.com", Password = "wrong-password" }, CancellationToken.None));

        Assert.Equal("Invalid email or password.", exception.Message);
        tokens.Verify(x => x.CreateToken(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task LoginAsync_WhenStudentPasswordIsInvalid_ThrowsInvalidCredentials()
    {
        var students = new Mock<IRepository<Student>>();
        var admins = new Mock<IRepository<AdminUser>>();
        var hasher = new Mock<IPasswordHasher>();
        var tokens = new Mock<ITokenService>();
        SetupQueries(students, admins, new[] { new Student { Email = "student@example.com", PasswordHash = "hash", Status = StudentStatus.Approved } });
        hasher.Setup(x => x.Verify("hash", "wrong-password")).Returns(false);
        var service = CreateService(students, admins, hasher, tokens);

        var exception = await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            service.LoginAsync(new LoginRequest { Email = "student@example.com", Password = "wrong-password" }, CancellationToken.None));

        Assert.Equal("Invalid email or password.", exception.Message);
        tokens.Verify(x => x.CreateToken(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task LoginAsync_WhenAdminIsInactive_ThrowsInvalidCredentialsWithoutVerifyingPassword()
    {
        var students = new Mock<IRepository<Student>>();
        var admins = new Mock<IRepository<AdminUser>>();
        var hasher = new Mock<IPasswordHasher>();
        var tokens = new Mock<ITokenService>();
        SetupQueries(students, admins, adminsData: new[] { new AdminUser { Email = "admin@example.com", PasswordHash = "hash", IsActive = false } });
        var service = CreateService(students, admins, hasher, tokens);

        var exception = await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            service.LoginAsync(new LoginRequest { Email = "admin@example.com", Password = "Password123!" }, CancellationToken.None));

        Assert.Equal("Invalid email or password.", exception.Message);
        hasher.Verify(x => x.Verify(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        tokens.Verify(x => x.CreateToken(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task LoginAsync_WhenStudentIsPending_ThrowsPendingApprovalMessage()
    {
        var students = new Mock<IRepository<Student>>();
        var admins = new Mock<IRepository<AdminUser>>();
        var hasher = new Mock<IPasswordHasher>();
        var tokens = new Mock<ITokenService>();
        SetupQueries(students, admins, new[] { new Student { Email = "student@example.com", PasswordHash = "hash", Status = StudentStatus.Pending } });
        hasher.Setup(x => x.Verify("hash", "Password123!")).Returns(true);
        var service = CreateService(students, admins, hasher, tokens);

        var exception = await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            service.LoginAsync(new LoginRequest { Email = "student@example.com", Password = "Password123!" }, CancellationToken.None));

        Assert.Equal("Your account is pending administrator approval.", exception.Message);
        tokens.Verify(x => x.CreateToken(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task LoginAsync_WhenStudentIsRejected_ThrowsRejectedRegistrationMessage()
    {
        var students = new Mock<IRepository<Student>>();
        var admins = new Mock<IRepository<AdminUser>>();
        var hasher = new Mock<IPasswordHasher>();
        var tokens = new Mock<ITokenService>();
        SetupQueries(students, admins, new[] { new Student { Email = "student@example.com", PasswordHash = "hash", Status = StudentStatus.Rejected } });
        hasher.Setup(x => x.Verify("hash", "Password123!")).Returns(true);
        var service = CreateService(students, admins, hasher, tokens);

        var exception = await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            service.LoginAsync(new LoginRequest { Email = "student@example.com", Password = "Password123!" }, CancellationToken.None));

        Assert.Equal("Your registration was rejected. Contact the administrator.", exception.Message);
        tokens.Verify(x => x.CreateToken(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task LoginAsync_WhenTokenCreationFails_PropagatesException()
    {
        var students = new Mock<IRepository<Student>>();
        var admins = new Mock<IRepository<AdminUser>>();
        var hasher = new Mock<IPasswordHasher>();
        var tokens = new Mock<ITokenService>();
        var student = new Student { StudentId = 12, Name = "Student", Email = "student@example.com", PasswordHash = "hash", Status = StudentStatus.Approved };
        SetupQueries(students, admins, new[] { student });
        hasher.Setup(x => x.Verify("hash", "Password123!")).Returns(true);
        tokens.Setup(x => x.CreateToken("12", "Student", student.Email, "Student"))
            .Throws(new InvalidOperationException("token failure"));
        var service = CreateService(students, admins, hasher, tokens);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.LoginAsync(new LoginRequest { Email = student.Email, Password = "Password123!" }, CancellationToken.None));

        Assert.Equal("token failure", exception.Message);
        tokens.Verify(x => x.CreateToken("12", "Student", student.Email, "Student"), Times.Once);
    }

    private static AuthService CreateService(
        Mock<IRepository<Student>> students,
        Mock<IRepository<AdminUser>> admins,
        Mock<IPasswordHasher> hasher,
        Mock<ITokenService> tokens) =>
        new(students.Object, admins.Object, hasher.Object, tokens.Object);

    private static void SetupQueries(
        Mock<IRepository<Student>> students,
        Mock<IRepository<AdminUser>> admins,
        IEnumerable<Student>? studentsData = null,
        IEnumerable<AdminUser>? adminsData = null)
    {
        students.Setup(x => x.Query(false))
            .Returns(new TestAsyncEnumerable<Student>(studentsData ?? Array.Empty<Student>()));
        admins.Setup(x => x.Query(false))
            .Returns(new TestAsyncEnumerable<AdminUser>(adminsData ?? Array.Empty<AdminUser>()));
    }

    private static RegisterStudentRequest CreateRegistrationRequest() => new()
    {
        Name = "Student User",
        Email = "student@example.com",
        Password = "Password123!",
        Department = "Computer Science",
        Age = 21,
        CGPA = 8.5m
    };

    private sealed class TestAsyncEnumerable<T> : EnumerableQuery<T>, IAsyncEnumerable<T>, IAsyncQueryProvider
    {
        public TestAsyncEnumerable(IEnumerable<T> enumerable) : base(enumerable)
        {
        }

        public TestAsyncEnumerable(Expression expression) : base(expression)
        {
        }

        public IAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken cancellationToken = default) =>
            new TestAsyncEnumerator<T>(((IEnumerable<T>)this).GetEnumerator());

        public TResult ExecuteAsync<TResult>(Expression expression, CancellationToken cancellationToken = default)
        {
            var resultType = typeof(TResult).GetGenericArguments()[0];
            var result = ((IQueryProvider)this).Execute(expression);
            return (TResult)typeof(Task)
                .GetMethod(nameof(Task.FromResult))!
                .MakeGenericMethod(resultType)
                .Invoke(null, new[] { result })!;
        }

        public TResult Execute<TResult>(Expression expression) =>
            ((IQueryProvider)this).Execute<TResult>(expression);

        public IAsyncEnumerable<TElement> CreateAsyncQuery<TElement>(Expression expression) =>
            new TestAsyncEnumerable<TElement>(expression);

        public IQueryable CreateQuery(Expression expression) =>
            new TestAsyncEnumerable<T>(expression);

        public IQueryable<TElement> CreateQuery<TElement>(Expression expression) =>
            new TestAsyncEnumerable<TElement>(expression);
    }

    private sealed class TestAsyncEnumerator<T>(IEnumerator<T> inner) : IAsyncEnumerator<T>
    {
        public T Current => inner.Current;

        public ValueTask<bool> MoveNextAsync() => new(inner.MoveNext());

        public ValueTask DisposeAsync()
        {
            inner.Dispose();
            return ValueTask.CompletedTask;
        }
    }
}
