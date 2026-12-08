using Moq;
using System;
using System.Collections.Generic;
using System.Text;
using WebApplication1.Data.Models;
using WebApplication1.Data.Repository.Contracts;
using WebApplication1.Services.Core;

namespace WebApplication1.Services.Tests
{
    [TestFixture]
    public class NotificationServiceTests
    {
        private INotificationService notificationService;
        private Mock<IUserRepository> userRepositoryMock;
        private Mock<INotificationRepository> notificationRepositoryMock;
        [SetUp]
        public void Setup()
        {
            this.userRepositoryMock = new Mock<IUserRepository>();
            this.notificationRepositoryMock = new Mock<INotificationRepository>();
            this.notificationService = new NotificationService(notificationRepositoryMock.Object, userRepositoryMock.Object);
        }
        [Test]
        public void Test00_Positive()
        {
            Assert.Pass();
        }

        //Tests for GetNotificationsForUser()
        //Test 1 - GetNotificationsForUser() should return notifications for a valid userId
        [Test]
        public void Test01_GetNotificationsForUser_ValidUserId_ReturnsNotifications_Positive()
        {
            // Arrange
            string userId = "user1";
            var notifications = new List<Notification>
            {
                new Notification { Id = Guid.NewGuid(), ReceiverId = userId, Message = "Notification 1", SentAt = DateTime.Now },
                new Notification { Id = Guid.NewGuid(), ReceiverId = userId, Message = "Notification 2", SentAt = DateTime.Now }
            };
            notificationRepositoryMock.Setup(repo => repo.GetAllAsNoTracking()).Returns(notifications.AsQueryable());

            // Act
            var result = notificationService.GetNotificationsForUser(userId);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Count(), Is.EqualTo(2));
        }

        //Test 2 - GetNotificationsForUser() should return an empty list for a userId with no notifications
        [Test]
        public void Test02_GetNotificationsForUser_UserIdWithNoNotifications_ReturnsEmptyList_Negative()
        {
            // Arrange
            string userId = "user1";
            var notifications = new List<Notification>();
            notificationRepositoryMock.Setup(repo => repo.GetAllAsNoTracking()).Returns(notifications.AsQueryable());

            // Act
            var result = notificationService.GetNotificationsForUser(userId);

            // Assert
            Assert.That(result, Is.Empty);
            Assert.That(result.Count(), Is.EqualTo(0));
        }

        //Test 3 - GetNotificationsForUser() should return an empty list for an invalid userId
        [Test]
        public void Test03_GetNotificationsForUser_InvalidUserId_ReturnsEmptyList_Negative()
        {
            // Arrange
            string userId = "user1";
            var notifications = new List<Notification>();
            notificationRepositoryMock.Setup(repo => repo.GetAllAsNoTracking()).Returns(notifications.AsQueryable());

            // Act
            var result = notificationService.GetNotificationsForUser("InvalidUserId");

            // Assert
            Assert.That(result, Is.Empty);
            Assert.That(result.Count(), Is.EqualTo(0));
        }

        //Test 4 - GetNotificationsForUser() should return notifications in descending order of SentAt
        [Test]
        public void Test04_GetNotificationsForUser_ReturnsNotificationsInDescendingOrder_Positive()
        {
            // Arrange
            string userId = "user1";
            var notifications = new List<Notification>
            {
                new Notification { Id = Guid.NewGuid(), ReceiverId = userId, Message = "Notification 1", SentAt = DateTime.Now.AddMinutes(-1) },
                new Notification { Id = Guid.NewGuid(), ReceiverId = userId, Message = "Notification 2", SentAt = DateTime.Now }
            };
            notificationRepositoryMock.Setup(repo => repo.GetAllAsNoTracking()).Returns(notifications.AsQueryable());

            // Act
            var result = notificationService.GetNotificationsForUser(userId);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.First().SentAt, Is.GreaterThan(result.Last().SentAt));
        }

        //Tests for SendNotificationAsync()
        //Test 5 - SendNotificationAsync() should return true for valid inputs
        [Test]
        public async Task Test05_SendNotificationAsync_ValidInputs_ReturnsTrue_Positive()
        {
            // Arrange
            string receiverId = "user1";
            string message = "Test notification";
            string comment = "Test comment";
            notificationRepositoryMock.Setup(repo => repo.Add(It.IsAny<Notification>()));
            notificationRepositoryMock.Setup(repo => repo.SaveChangesAsync()).ReturnsAsync(1);

            // Act
            var result = await notificationService.SendNotificationAsync(receiverId, message, comment);

            // Assert
            Assert.That(result, Is.True);
        }

        //Test 6 - SendNotificationAsync() should return false for null or whitespace receiverId
        [TestCase("")]
        [TestCase("   ")]
        [TestCase(null)]
        public async Task Test06_SendNotificationAsync_NullOrWhitespaceReceiverId_ReturnsFalse_Negative(string? receiverId)
        {
            // Arrange
            string message = "Test notification";
            string comment = "Test comment";
            notificationRepositoryMock.Setup(repo => repo.Add(It.IsAny<Notification>()));
            notificationRepositoryMock.Setup(repo => repo.SaveChangesAsync()).ReturnsAsync(1);

            // Act
            var result = await notificationService.SendNotificationAsync(receiverId, message, comment);

            // Assert
            Assert.That(result, Is.False);
        }
        //Test 7 - SendNotificationAsync() should return false for null or whitespace message
        [TestCase("")]
        [TestCase("   ")]
        [TestCase(null)]
        public async Task Test07_SendNotificationAsync_NullOrWhitespaceMessage_ReturnsFalse_Negative(string? message)
        {
            // Arrange
            string? receiverId = "user1";
            string comment = "Test comment";
            notificationRepositoryMock.Setup(repo => repo.Add(It.IsAny<Notification>()));
            notificationRepositoryMock.Setup(repo => repo.SaveChangesAsync()).ReturnsAsync(1);

            // Act
            var result = await notificationService.SendNotificationAsync(receiverId, message, comment);

            // Assert
            Assert.That(result, Is.False);
        }

        //Test 8 - SendNotificationAsync() should return false if an exception occurs during saving changes
        [Test]
        public async Task Test08_SendNotificationAsync_ExceptionDuringSaveChanges_ReturnsFalse_Negative()
        {
            // Arrange
            string receiverId = "user1";
            string message = "Test notification";
            string comment = "Test comment";
            notificationRepositoryMock.Setup(repo => repo.Add(It.IsAny<Notification>()));
            notificationRepositoryMock.Setup(repo => repo.SaveChangesAsync()).ThrowsAsync(new Exception("Database error"));
            // Act
            var result = await notificationService.SendNotificationAsync(receiverId, message, comment);
            // Assert
            Assert.That(result, Is.False);
        }

        //Tests for DeleteNotification()
        //Test 9 - DeleteNotification() should return true for valid userId and notificationId
        [Test]
        public void Test09_DeleteNotification_ValidUserIdAndNotificationId_ReturnsTrue_Positive()
        {
            // Arrange
            string userId = "user1";
            Guid notificationId = Guid.NewGuid();
            var notification = new Notification { Id = notificationId, ReceiverId = userId, Message = "Test notification", SentAt = DateTime.Now };
            notificationRepositoryMock.Setup(repo => repo.GetAllAsNoTracking()).Returns(new List<Notification> { notification }.AsQueryable());
            notificationRepositoryMock.Setup(repo => repo.Remove(notification));
            notificationRepositoryMock.Setup(repo => repo.SaveChanges()).Returns(1);
            // Act
            var result = notificationService.DeleteNotification(userId, notificationId);
            // Assert
            Assert.That(result, Is.True);
        }

        //Test 10 - DeleteNotification() should return false for invalid userId
        [Test]
        public void Test10_DeleteNotification_InvalidUserId_ReturnsFalse_Negative()
        {
            // Arrange
            string userId = "user1";
            Guid notificationId = Guid.NewGuid();
            var notification = new Notification { Id = notificationId, ReceiverId = userId, Message = "Test notification", SentAt = DateTime.Now };
            notificationRepositoryMock.Setup(repo => repo.GetAllAsNoTracking()).Returns(new List<Notification> { notification }.AsQueryable());
            notificationRepositoryMock.Setup(repo => repo.Remove(notification));
            notificationRepositoryMock.Setup(repo => repo.SaveChanges()).Returns(1);
            // Act
            var result = notificationService.DeleteNotification("InvalidUser", notificationId);
            // Assert
            Assert.That(result, Is.False);
        }

        //Test 11 - DeleteNotification() should return false for invalid notificationId
        [Test]
        public void Test11_DeleteNotification_InvalidNotificationId_ReturnsFalse_Negative()
        {
            // Arrange
            string userId = "user1";
            Guid notificationId = Guid.NewGuid();
            var notification = new Notification { Id = notificationId, ReceiverId = userId, Message = "Test notification", SentAt = DateTime.Now };
            notificationRepositoryMock.Setup(repo => repo.GetAllAsNoTracking()).Returns(new List<Notification> { notification }.AsQueryable());
            notificationRepositoryMock.Setup(repo => repo.Remove(notification));
            notificationRepositoryMock.Setup(repo => repo.SaveChanges()).Returns(1);
            // Act
            var result = notificationService.DeleteNotification(userId, Guid.NewGuid());
            // Assert
            Assert.That(result, Is.False);
        }

        //Tests for DeleteAllNotificationForUser()
        //Test 12 - DeleteAllNotificationForUser() should return true for valid userId with notifications
        [Test]
        public void Test12_DeleteAllNotificationForUser_ValidUserIdWithNotifications_ReturnsTrue_Positive()
        {
            // Arrange
            string userId = "user1";
            List<Notification> notifications = new List<Notification>
            {
                new Notification { Id = Guid.NewGuid(), ReceiverId = userId, Message = "Notification 1", SentAt = DateTime.Now },
                new Notification { Id = Guid.NewGuid(), ReceiverId = userId, Message = "Notification 2", SentAt = DateTime.Now }
            };
            notificationRepositoryMock.Setup(repo => repo.GetAllAsNoTracking()).Returns(notifications.AsQueryable());
            notificationRepositoryMock.Setup(repo => repo.Remove(It.IsAny<Notification>())).Callback<Notification>(n => notifications.Remove(n));
            notificationRepositoryMock.Setup(repo => repo.SaveChanges()).Returns(1);
            // Act
            var result = notificationService.DeleteAllNotificationForUser(userId);
            // Assert
            Assert.That(result, Is.True);
            Assert.That(notifications.Count, Is.EqualTo(0));
            notificationRepositoryMock.Verify(repo => repo.Remove(It.IsAny<Notification>()), Times.Exactly(2));
            notificationRepositoryMock.Verify(repo => repo.SaveChanges(), Times.Once);
        }

        //Test 13 - DeleteAllNotificationForUser() should return false for valid userId with no notifications
        [Test]
        public void Test13_DeleteAllNotificationForUser_ValidUserIdWithNoNotifications_ReturnsFalse_Negative()
        {
            string userId = "user1";
            List<Notification> notifications = new List<Notification>(); // Empty list
            notificationRepositoryMock.Setup(repo => repo.GetAllAsNoTracking()).Returns(notifications.AsQueryable());
            notificationRepositoryMock.Setup(repo => repo.Remove(It.IsAny<Notification>())).Callback<Notification>(n => notifications.Remove(n));
            notificationRepositoryMock.Setup(repo => repo.SaveChanges()).Returns(1);

            // Act
            var result = notificationService.DeleteAllNotificationForUser(userId);

            // Assert
            Assert.That(result, Is.False);
            Assert.That(notifications.Count, Is.EqualTo(0));
        }
        //Test 14 - DeleteAllNotificationForUser() should return false for invalid userId
        [Test]
        public void Test14_DeleteAllNotificationForUser_InvalidUserId_ReturnsFalse_Negative()
        {
            string userId = "user1";
            List<Notification> notifications = new List<Notification>
            {
                new Notification { Id = Guid.NewGuid(), ReceiverId = userId, Message = "Notification 1", SentAt = DateTime.Now },
                new Notification { Id = Guid.NewGuid(), ReceiverId = userId, Message = "Notification 2", SentAt = DateTime.Now }
            };
            notificationRepositoryMock.Setup(repo => repo.GetAllAsNoTracking()).Returns(notifications.AsQueryable());
            notificationRepositoryMock.Setup(repo => repo.Remove(It.IsAny<Notification>())).Callback<Notification>(n => notifications.Remove(n));
            notificationRepositoryMock.Setup(repo => repo.SaveChanges()).Returns(1);
            // Act
            var result = notificationService.DeleteAllNotificationForUser("InvalidUserId");
            // Assert
            Assert.That(result, Is.False);
            Assert.That(notifications.Count, Is.EqualTo(2));
            notificationRepositoryMock.Verify(repo => repo.Remove(It.IsAny<Notification>()), Times.Never);
            notificationRepositoryMock.Verify(repo => repo.SaveChanges(), Times.Never);
        }

        //Tests for SendNotificationToUser()
        //Test 15 - SendNotificationToUser() should return true for valid receiverId and message
        [Test]
        public void Test15_SendNotificationToUser_ValidReceiverIdAndMessage_ReturnsTrue_Positive()
        {
            // Arrange
            string receiverId = "user1";
            string message = "Test notification";
            string comment = "Test comment";
            var receiver = new ApplicationUser { Id = receiverId, UserName = "TestUser" };
            userRepositoryMock.Setup(repo => repo.GetAllAsNoTracking()).Returns(new List<ApplicationUser> { receiver }.AsQueryable());
            notificationRepositoryMock.Setup(repo => repo.Add(It.IsAny<Notification>()));
            notificationRepositoryMock.Setup(repo => repo.SaveChanges()).Returns(1);
            // Act
            var result = notificationService.SendNotificationToUser(receiverId, message, comment);
            // Assert
            Assert.That(result, Is.True);
            notificationRepositoryMock.Verify(repo => repo.Add(It.IsAny<Notification>()), Times.Once);
            notificationRepositoryMock.Verify(repo => repo.SaveChanges(), Times.Once);
        }

        //Test 16 - SendNotificationToUser() should return false for invalid receiverId
        [Test]
        public void Test16_SendNotificationToUser_InvalidReceiverId_ReturnsFalse_Negative()
        {
            // Arrange
            string receiverId = "user1";
            string message = "Test notification";
            string comment = "Test comment";
            var receiver = new ApplicationUser { Id = receiverId, UserName = "TestUser" };
            userRepositoryMock.Setup(repo => repo.GetAllAsNoTracking()).Returns(new List<ApplicationUser> { receiver }.AsQueryable());
            notificationRepositoryMock.Setup(repo => repo.Add(It.IsAny<Notification>()));
            notificationRepositoryMock.Setup(repo => repo.SaveChanges()).Returns(1);
            // Act
            var result = notificationService.SendNotificationToUser("InvalidId", message, comment);
            // Assert
            Assert.That(result, Is.False);
            notificationRepositoryMock.Verify(repo => repo.Add(It.IsAny<Notification>()), Times.Never);
            notificationRepositoryMock.Verify(repo => repo.SaveChanges(), Times.Never);
        }

        //Tests for SendNotificationToAllUsers()
        //Test 17 - SendNotificationToAllUsers() should return true and send notifications to all users
        [Test]
        public void Test17_SendNotificationToAllUsers_ValidMessageAndComment_ReturnsTrue_Positive()
        {
            // Arrange
            string message = "Test notification";
            string comment = "Test comment";
            var users = new List<ApplicationUser>
            {
                new ApplicationUser { Id = "user1", UserName = "User 1" },
                new ApplicationUser { Id = "user2", UserName = "User 2" }
            };
            userRepositoryMock.Setup(repo => repo.GetAllAsNoTracking()).Returns(users.AsQueryable());
            notificationRepositoryMock.Setup(repo => repo.Add(It.IsAny<Notification>()));
            notificationRepositoryMock.Setup(repo => repo.SaveChanges()).Returns(1);
            // Act
            var result = notificationService.SendNotificationToAllUsers(message, comment);
            // Assert
            Assert.That(result, Is.True);
            notificationRepositoryMock.Verify(repo => repo.Add(It.IsAny<Notification>()), Times.Exactly(users.Count));
            notificationRepositoryMock.Verify(repo => repo.SaveChanges(), Times.Once);
        }

        //Test 18 - SendNotificationToAllUsers() should return true and send notifications to all users even if there are no users
        [Test]
        public void Test18_SendNotificationToAllUsers_NoUsers_ReturnsTrue_Positive()
        {
            // Arrange
            string message = "Test notification";
            string comment = "Test comment";
            var users = new List<ApplicationUser>();
            userRepositoryMock.Setup(repo => repo.GetAllAsNoTracking()).Returns(users.AsQueryable());
            notificationRepositoryMock.Setup(repo => repo.Add(It.IsAny<Notification>()));
            notificationRepositoryMock.Setup(repo => repo.SaveChanges()).Returns(1);
            // Act
            var result = notificationService.SendNotificationToAllUsers(message, comment);
            // Assert
            Assert.That(result, Is.True);
            notificationRepositoryMock.Verify(repo => repo.Add(It.IsAny<Notification>()), Times.Exactly(users.Count));
            notificationRepositoryMock.Verify(repo => repo.SaveChanges(), Times.Once);
        }

        //Test 19 - SendNotificationToAllUsers() should return true and send notifications to all users even if there is only one user
        [Test]
        public void Test19_SendNotificationToAllUsers_OneUser_ReturnsTrue_Positive()
        {
            string message = "Test notification";
            string comment = "Test comment";
            var users = new List<ApplicationUser>
            {
                new ApplicationUser { Id = "user1", UserName = "User 1" }
            };
            userRepositoryMock.Setup(repo => repo.GetAllAsNoTracking()).Returns(users.AsQueryable());
            notificationRepositoryMock.Setup(repo => repo.Add(It.IsAny<Notification>()));
            notificationRepositoryMock.Setup(repo => repo.SaveChanges()).Returns(1);
            // Act
            var result = notificationService.SendNotificationToAllUsers(message, comment);
            // Assert
            Assert.That(result, Is.True);
            notificationRepositoryMock.Verify(repo => repo.Add(It.IsAny<Notification>()), Times.Exactly(users.Count));
            notificationRepositoryMock.Verify(repo => repo.SaveChanges(), Times.Once);
        }

        //Test 20 - SendNotificationToAllUsers() should return false for null message
        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void Test20_SendNotificationToAllUsers_NullMessage_ReturnsFalse_Negative(string? message)
        {
            // Arrange
            string comment = "Test comment";
            var users = new List<ApplicationUser>
            {
                new ApplicationUser { Id = "user1", UserName = "User 1" },
                new ApplicationUser { Id = "user2", UserName = "User 2" }
            };
            userRepositoryMock.Setup(repo => repo.GetAllAsNoTracking()).Returns(users.AsQueryable());
            notificationRepositoryMock.Setup(repo => repo.Add(It.IsAny<Notification>()));
            notificationRepositoryMock.Setup(repo => repo.SaveChanges()).Returns(1);
            // Act
            var result = notificationService.SendNotificationToAllUsers(message, comment);
            // Assert
            Assert.That(result, Is.False);
            notificationRepositoryMock.Verify(repo => repo.Add(It.IsAny<Notification>()), Times.Exactly(0));
            notificationRepositoryMock.Verify(repo => repo.SaveChanges(), Times.Never);
        }
    }
}
