using API.Controllers;
using API.Data;
using API.Models;
using Microsoft.EntityFrameworkCore;
using Moq;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace Tests.UnitTests
{
    public class UserControllerTests
    {
        private readonly UsersController _controller;
        private readonly ApplicationDbContext _context;

        public UserControllerTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDatabase")
                .Options;

            _context = new ApplicationDbContext(options);
            _controller = new UsersController(_context);
        }

        [Fact]
        public async Task GetUsers_ReturnsAllUsers()
        {
            // Arrange
            _context.Users.Add(new User { Id = 1, Username = "test1", Password = "pass1", Role = "Admin" });
            _context.Users.Add(new User { Id = 2, Username = "test2", Password = "pass2", Role = "User" });
            _context.SaveChanges();

            // Act
            var result = await _controller.GetUsers();

            // Assert
            Assert.Equal(2, result.Value.Count());
        }

        [Fact]
        public async Task GetUser_ReturnsCorrectUser()
        {
            // Arrange
            _context.Users.Add(new User { Id = 1, Username = "test1", Password = "pass1", Role = "Admin" });
            _context.SaveChanges();

            // Act
            var result = await _controller.GetUser(1);

            // Assert
            Assert.Equal("test1", result.Value.Username);
        }
    }
}