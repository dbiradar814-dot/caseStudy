using NUnit.Framework;
using Moq;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Configuration;

using Profile.Api.Controllers;
using Profile.Data;
using Profile.Models;
using profile.clients;
using Profile.Api.DTOs;

namespace Profile.Tests
{
    [TestFixture]
    public class UsersControllerTests
    {
        private const string TestPasswordRaw    = "T3st@P4ssw0rd!";
        private const string TestPasswordOldRaw = "0ldP@ssw0rd!";
        private const string TestPasswordNewRaw = "N3wP@ssw0rd!";

        private ProfileDbContext _db;
        private Mock<IEmailClient> _emailMock;
        private Mock<IConfiguration> _configMock;
        private UsersController _controller;

        [TearDown]
        public void TearDown() => _db.Dispose();

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<ProfileDbContext>()
                .UseInMemoryDatabase(databaseName: System.Guid.NewGuid().ToString())
                .Options;

            _db = new ProfileDbContext(options);
            _db.Database.EnsureCreated();

            _emailMock = new Mock<IEmailClient>();
            _emailMock.Setup(e => e.Send(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
                      .Returns(Task.CompletedTask);

            _configMock = new Mock<IConfiguration>();
            _configMock.Setup(c => c["AdminEmail"]).Returns("admin@test.com");

            var httpContextAccessorMock = new Mock<IHttpContextAccessor>();
            httpContextAccessorMock.Setup(x => x.HttpContext).Returns(new DefaultHttpContext());

            var cartHttpClient = new System.Net.Http.HttpClient { BaseAddress = new Uri("http://localhost:5239") };
            var cartClient = new CartClient(cartHttpClient, httpContextAccessorMock.Object);

            _controller = new UsersController(_db, _emailMock.Object, _configMock.Object, cartClient);
        }

        private void SetIdentity(int userId, string role)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                new Claim(ClaimTypes.Role, role)
            };
            var identity = new ClaimsIdentity(claims, "TestAuth");
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) }
            };
        }

        [Test]
        public async Task Register_ShouldReturnCreated()
        {
            var dto = new RegistrationDto
            {
                Username = "john",
                Email    = "john@test.com",
                Password = TestPasswordRaw,
                Phone    = "9999999999"
            };

            var result = await _controller.Register(dto);

            Assert.IsInstanceOf<CreatedAtActionResult>(result);
            Assert.AreEqual(1, _db.Users.Count());
        }

        [Test]
        public async Task Register_ShouldHashPassword()
        {
            var dto = new RegistrationDto
            {
                Username = "john",
                Email    = "john@test.com",
                Password = TestPasswordRaw,
                Phone    = "9999999999"
            };

            await _controller.Register(dto);

            var saved = _db.Users.First();
            Assert.AreNotEqual(TestPasswordRaw, saved.Password);
            Assert.IsTrue(BCrypt.Net.BCrypt.Verify(TestPasswordRaw, saved.Password));
        }

        [Test]
        public async Task Register_DuplicateEmail_ShouldReturnConflict()
        {
            _db.Users.Add(new UserProfile { Id = 1, Username = "existing", Email = "john@test.com", Password = "x", Phone = "1234567890", RoleId = 2 });
            _db.SaveChanges();

            var dto = new RegistrationDto { Username = "john2", Email = "john@test.com", Password = TestPasswordRaw, Phone = "9999999999" };

            var result = await _controller.Register(dto);

            Assert.IsInstanceOf<ConflictObjectResult>(result);
        }

        [Test]
        public async Task GetAll_ShouldReturnUsers()
        {
            SetIdentity(9, "Admin");

            _db.Users.AddRange(
                new UserProfile { Id = 1, Username = "A", Email = "a@test.com", Password = "x", Phone = "1111111111", RoleId = 1 },
                new UserProfile { Id = 2, Username = "B", Email = "b@test.com", Password = "x", Phone = "2222222222", RoleId = 2 }
            );
            _db.SaveChanges();

            var response = await _controller.GetAll();
            var ok = response.Result as OkObjectResult;

            Assert.IsNotNull(ok);
            var list = ok!.Value as IEnumerable<UserDto>;
            Assert.AreEqual(2, list!.Count());
        }

        [Test]
        public async Task GetById_ShouldReturnUser()
        {
            SetIdentity(9, "Admin");

            _db.Users.Add(new UserProfile { Id = 10, Username = "Test", Email = "t@test.com", Password = "x", Phone = "3333333333", RoleId = 1 });
            _db.SaveChanges();

            var response = await _controller.GetById(10);
            var ok = response.Result as OkObjectResult;

            Assert.IsNotNull(ok);
            var user = ok!.Value as UserDto;
            Assert.AreEqual(10, user!.Id);
        }

        [Test]
        public async Task ChangePassword_ShouldUpdatePassword()
        {
            var hashed = BCrypt.Net.BCrypt.HashPassword(TestPasswordOldRaw);
            _db.Users.Add(new UserProfile { Id = 50, Username = "Test", Email = "cp@test.com", Password = hashed, Phone = "5555555555", RoleId = 2 });
            _db.SaveChanges();

            SetIdentity(50, "User");

            var result = await _controller.ChangePassword(TestPasswordOldRaw, TestPasswordNewRaw);

            Assert.IsInstanceOf<NoContentResult>(result);
            var updated = _db.Users.Find(50);
            Assert.IsTrue(BCrypt.Net.BCrypt.Verify(TestPasswordNewRaw, updated!.Password));
        }

        [Test]
        public async Task AddAddress_ShouldAddAddressToUser()
        {
            _db.Users.Add(new UserProfile { Id = 20, Username = "TestUser", Email = "addr@test.com", Password = "x", Phone = "6666666666", RoleId = 2 });
            _db.SaveChanges();

            SetIdentity(20, "User");

            var address = new AddressDto(0, "Street1", "City1", "State1", "India", "123456");

            var result = await _controller.AddAddress(address);

            Assert.IsInstanceOf<OkObjectResult>(result);
            Assert.AreEqual(1, _db.Addresses.Count(a => a.UserId == 20));
        }
    }
}
