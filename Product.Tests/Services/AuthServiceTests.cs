using Microsoft.Extensions.Configuration;
using Product.Manager.DTOs;
using Product.Manager.Exceptions;
using Product.Manager.Interface;
using Product.Manager.Service;
using Product.Domain;
using System.Security.Cryptography;
using System.Text;
using UserEntity = Product.Domain.User;
using Xunit;

namespace Product.Tests.Services
{
    public class AuthServiceTests
    {
        [Fact]
        public async Task RegisterAsync_WhenUsernameAlreadyExists_ShouldThrowConflict()
        {
            var repository = new FakeUserRepository();
            repository.Seed(new UserEntity
            {
                Id = 1,
                Username = "john",
                PasswordHash = HashPassword("123456"),
                Role = UserRole.User,
                IsActive = true
            });

            var service = new AuthService(repository, BuildConfiguration());

            await Assert.ThrowsAsync<ConflictException>(() => service.RegisterAsync(new RegisterRequest
            {
                Username = "john",
                Password = "123456"
            }, CancellationToken.None));
        }

        [Fact]
        public async Task RegisterAsync_WhenRequestIsValid_ShouldPersistUserAndReturnToken()
        {
            var repository = new FakeUserRepository();
            var service = new AuthService(repository, BuildConfiguration());

            var result = await service.RegisterAsync(new RegisterRequest
            {
                Username = "maria",
                Password = "123456"
            }, CancellationToken.None);

            Assert.NotEmpty(result.Token);
            Assert.Equal("maria", result.Username);
            Assert.Equal(UserRole.User, result.Role);
            Assert.Single(repository.Users);
            Assert.NotEqual("123456", repository.Users[0].PasswordHash);
        }

        [Fact]
        public async Task LoginAsync_WhenPasswordIsInvalid_ShouldThrowUnauthorized()
        {
            var repository = new FakeUserRepository();
            repository.Seed(new UserEntity
            {
                Id = 3,
                Username = "ana",
                PasswordHash = HashPassword("abcdef"),
                Role = UserRole.User,
                IsActive = true
            });

            var service = new AuthService(repository, BuildConfiguration());

            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => service.LoginAsync(new LoginRequest
            {
                Username = "ana",
                Password = "123456"
            }, CancellationToken.None));
        }

        [Fact]
        public async Task LoginAsync_WhenCredentialsAreValid_ShouldReturnToken()
        {
            var repository = new FakeUserRepository();
            repository.Seed(new UserEntity
            {
                Id = 5,
                Username = "carlos",
                PasswordHash = HashPassword("123456"),
                Role = UserRole.User,
                IsActive = true
            });

            var service = new AuthService(repository, BuildConfiguration());

            var result = await service.LoginAsync(new LoginRequest
            {
                Username = "carlos",
                Password = "123456"
            }, CancellationToken.None);

            Assert.NotEmpty(result.Token);
            Assert.Equal("carlos", result.Username);
            Assert.Equal(UserRole.User, result.Role);
        }

        private static IConfiguration BuildConfiguration()
        {
            return new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["Jwt:Key"] = "TesteAbstraSecretKey12345474758884AD$DFDFDGADADFEadasdf",
                    ["Jwt:Issuer"] = "ProductApi",
                    ["Jwt:Audience"] = "ProductApiUsers"
                })
                .Build();
        }

        private static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }

        private sealed class FakeUserRepository : IUserRepository
        {
            public List<UserEntity> Users { get; } = [];

            public Task AddAsync(UserEntity user, CancellationToken cancellationToken = default)
            {
                user.Id = Users.Count + 1;
                Users.Add(user);
                return Task.CompletedTask;
            }

            public Task<UserEntity?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default)
            {
                return Task.FromResult(Users.FirstOrDefault(u => u.Username == username && u.IsActive));
            }

            public void Seed(UserEntity user)
            {
                Users.Add(user);
            }
        }
    }
}
