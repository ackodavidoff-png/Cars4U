using MockQueryable;
using MockQueryable.Moq;
using Moq;
using System.Data.Entity;
using WebApplication1.Data.Models;
using WebApplication1.Data.Repository.Contracts;
using WebApplication1.Services;
using WebApplication1.Services.Core;

namespace WebApplication1.Services.Tests
{
    [TestFixture]
    public class UserServiceTests
    {
        private Mock<IUserRepository> userRepositoryMock;
        private IUserService userService;
        [SetUp]
        public void Setup()
        {
            userRepositoryMock = new Mock<IUserRepository>();
            userService = new UserService(userRepositoryMock.Object);
        }
        [Test]
        public void Test00_Positive()
        {
            Assert.Pass();
        }

        //Tests for GetAllUsers() method
        //Test 1 - GetAllUsers() should return all users in the database
        [Test]
        public void Test01_GetAllUsers_ShouldReturnAllUsers_Positive()
        {
            //Arrange
            List<ApplicationUser> users = new List<ApplicationUser>()
            {
                new ApplicationUser() { Id = "1", FirstName = "John", LastName = "Doe" },
                new ApplicationUser() { Id = "2", FirstName = "Jane", LastName = "Smith" }
            };
            IQueryable<ApplicationUser> usersMock = users.BuildMock();
            userRepositoryMock.Setup(x => x.GetAllAsNoTracking()).Returns(usersMock);
            //Act
            IEnumerable<ApplicationUser> result = userService.GetAllUsers();
            //Assert
            Assert.That(users.Count, Is.EqualTo(result.Count()));
            foreach (var user in users)
            {
                Assert.That(result.Any(u => u.Id == user.Id && u.FirstName == user.FirstName && u.LastName == user.LastName), Is.True);
            }
        }

        //Test 2 - GetAllUsers() should return an empty list if there are no users in the database
        [Test]
        public void Test02_GetAllUsers_ShouldReturnEmptyList_Negative()
        {
            //Arrange
            List<ApplicationUser> users = new List<ApplicationUser>(); // Empty list of users
            IQueryable<ApplicationUser> usersMock = users.AsQueryable();
            userRepositoryMock.Setup(x => x.GetAll()).Returns(usersMock);
            //Act
            var result = userService.GetAllUsers();
            //Assert
            Assert.That(result.Count(), Is.EqualTo(0));
        }

        //Tests for GetUserDetailsAsync() method
        //Test 3 - GetUserDetailsAsync() should return the user details for a valid user id
        [Test]
        public async Task Test03_GetUserDetailsAsync_ShouldReturnUserDetails_Positive()
        {
            //Arrange
            string userId = "1";
            List<ApplicationUser> users = new List<ApplicationUser>()
            {
                new ApplicationUser() { Id = "1", FirstName = "John", LastName = "Doe" },
                new ApplicationUser() { Id = "2", FirstName = "Jane", LastName = "Smith" }
            };
            IQueryable<ApplicationUser> usersMock = users.BuildMock();
            ApplicationUser user = users.FirstOrDefault(u => u.Id == userId);
            userRepositoryMock.Setup(x => x.GetAllAsNoTracking()).Returns(usersMock);
            //Act
            ApplicationUser result = await userService.GetUserDetailsAsync(userId);
            //Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Id, Is.EqualTo(user.Id));
            Assert.That(result.FirstName, Is.EqualTo(user.FirstName));
            Assert.That(result.LastName, Is.EqualTo(user.LastName));
        }

        //Test 4 - GetUserDetailsAsync() should return null for an invalid user id
        [Test]
        public async Task Test04_GetUserDetailsAsync_ShouldReturnNull_Negative()
        {
            //Arrange
            string userId = "3"; // Invalid user id
            List<ApplicationUser> users = new List<ApplicationUser>()
            {
                new ApplicationUser() { Id = "1", FirstName = "John", LastName = "Doe" },
                new ApplicationUser() { Id = "2", FirstName = "Jane", LastName = "Smith" }
            };
            IQueryable<ApplicationUser> usersMock = users.BuildMock();
            userRepositoryMock.Setup(x => x.GetAllAsNoTracking()).Returns(usersMock);
            //Act
            ApplicationUser result = await userService.GetUserDetailsAsync(userId);
            //Assert
            Assert.That(result, Is.Null);
        }
    }
}
