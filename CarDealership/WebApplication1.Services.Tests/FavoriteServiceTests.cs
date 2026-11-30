using MockQueryable;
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
    public class FavoriteServiceTests
    {
        private Mock<IFavoriteRepository> favoriteRepositoryMock;
        private IFavoriteService favoriteService;
        [SetUp]
        public void Setup()
        {
            favoriteRepositoryMock = new Mock<IFavoriteRepository>();
            favoriteService = new FavoriteService(favoriteRepositoryMock.Object);
        }
        [Test]
        public void Test00_Positive()
        {
            Assert.Pass();
        }

        //Tests for AddToFavoritesAsync() method
        //Test 1 - AddToFavoritesAsync() should return true if the favorite was added successfully
        [Test]
        public async Task Test01_AddToFavoritesAsync_ShouldReturnTrue_Positive()
        {
            //Arrange
            string userId = "1";
            Guid carId = Guid.NewGuid();
            ApplicationUser user = new ApplicationUser() { Id = userId, FirstName = "John", LastName = "Doe" };
            Car car = new Car() { Id = carId, Brand = "Toyota", Model = "Camry", SellerId = userId, Seller = user };
            List<Favorite> favorites = new List<Favorite>();
            favoriteRepositoryMock.Setup(x => x.GetAllAsNoTracking()).Returns(favorites.BuildMock());
            favoriteRepositoryMock.Setup(x => x.Add(It.IsAny<Favorite>()))
                .Callback<Favorite>(favorite => favorites.Add(favorite));
            favoriteRepositoryMock.Setup(x => x.SaveChangesAsync()).ReturnsAsync(1);

            //Act
            bool result = await favoriteService.AddToFavoritesAsync(userId, carId);

            //Assert
            Assert.That(result, Is.True);
            Assert.That(favorites, Has.Count.EqualTo(1));
            Assert.That(favorites[0].UserId, Is.EqualTo(userId));
            Assert.That(favorites[0].CarId, Is.EqualTo(carId));
            favoriteRepositoryMock.Verify(x => x.Add(It.IsAny<Favorite>()), Times.Once);
            favoriteRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
        }

        //Test 2 - AddToFavoritesAsync() should return false if the favorite already exists
        [Test]
        public async Task Test02_AddToFavoritesAsync_ShouldReturnFalse_Negative()
        {
            //Arrange
            string userId = "1";
            Guid carId = Guid.NewGuid();
            ApplicationUser user = new ApplicationUser() { Id = userId, FirstName = "John", LastName = "Doe" };
            Car car = new Car() { Id = carId, Brand = "Toyota", Model = "Camry", SellerId = userId, Seller = user };
            List<Favorite> favorites = new List<Favorite>()
            {
                new Favorite() { UserId = userId, CarId = carId }
            };
            favoriteRepositoryMock.Setup(x => x.GetAllAsNoTracking()).Returns(favorites.BuildMock());
            favoriteRepositoryMock.Setup(x => x.Add(It.IsAny<Favorite>()))
                .Callback<Favorite>(favorite => favorites.Add(favorite));
            favoriteRepositoryMock.Setup(x => x.SaveChangesAsync()).ReturnsAsync(1);
            //Act
            bool result = await favoriteService.AddToFavoritesAsync(userId, carId);
            //Assert
            Assert.That(result, Is.False);
            Assert.That(favorites, Has.Count.EqualTo(1));
            favoriteRepositoryMock.Verify(x => x.Add(It.IsAny<Favorite>()), Times.Never);
            favoriteRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
        }

        //Test 3 - AddToFavoritesAsync() should return false if an exception is thrown
        [Test]
        public async Task Test03_AddToFavoritesAsync_ShouldReturnFalse_Exception()
        {
            //Arrange
            string userId = "1";
            Guid carId = Guid.NewGuid();
            favoriteRepositoryMock.Setup(x => x.GetAllAsNoTracking()).Throws(new Exception());

            //Act
            bool result = await favoriteService.AddToFavoritesAsync(userId, carId);

            //Assert
            Assert.That(result, Is.False);
        }

        //Tests for RemoveFromFavoritesAsync() method
        //Test 4 - RemoveFromFavoritesAsync() should return true if the favorite was removed successfully
        [Test]
        public async Task Test04_RemoveFromFavoritesAsync_ShouldReturnTrue_Positive()
        {
            //Arrange
            string userId = "1";
            Guid carId = Guid.NewGuid();
            ApplicationUser user = new ApplicationUser() { Id = userId, FirstName = "John", LastName = "Doe" };
            Car car = new Car() { Id = carId, Brand = "Toyota", Model = "Camry", SellerId = userId, Seller = user };
            List<Favorite> favorites = new List<Favorite>()
            {
                new Favorite() { UserId = userId, CarId = carId, Car = car }
            };
            favoriteRepositoryMock.Setup(x => x.GetAllAsNoTracking()).Returns(favorites.BuildMock());
            favoriteRepositoryMock.Setup(x => x.Remove(It.IsAny<Favorite>()))
                .Callback<Favorite>(favorite => favorites.Remove(favorite));
            favoriteRepositoryMock.Setup(x => x.SaveChangesAsync()).ReturnsAsync(1);
            //Act
            bool result = await favoriteService.RemoveFromFavoritesAsync(userId, carId);
            //Assert
            Assert.That(result, Is.True);
            Assert.That(favorites, Has.Count.EqualTo(0));
            favoriteRepositoryMock.Verify(x => x.Remove(It.IsAny<Favorite>()), Times.Once);
            favoriteRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
        }

        //Test 5 - RemoveFromFavoritesAsync() should return false if the favorite does not exist
        [Test]
        public async Task Test05_RemoveFromFavoritesAsync_ShouldReturnFalse_Negative()
        {
            //Arrange
            string userId = "1";
            Guid carId = Guid.NewGuid();
            List<Favorite> favorites = new List<Favorite>();
            favoriteRepositoryMock.Setup(x => x.GetAllAsNoTracking()).Returns(favorites.BuildMock());
            favoriteRepositoryMock.Setup(x => x.Remove(It.IsAny<Favorite>()))
                .Callback<Favorite>(favorite => favorites.Remove(favorite));
            favoriteRepositoryMock.Setup(x => x.SaveChangesAsync()).ReturnsAsync(1);
            //Act
            bool result = await favoriteService.RemoveFromFavoritesAsync(userId, carId);
            //Assert
            Assert.That(result, Is.False);
            Assert.That(favorites, Has.Count.EqualTo(0));
            favoriteRepositoryMock.Verify(x => x.Remove(It.IsAny<Favorite>()), Times.Never);
            favoriteRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
        }

        //Test 6 - RemoveFromFavoritesAsync() should return false if an exception is thrown
        [Test]
        public async Task Test06_RemoveFromFavoritesAsync_ShouldReturnFalse_Exception()
        {
            //Arrange
            string userId = "1";
            Guid carId = Guid.NewGuid();
            favoriteRepositoryMock.Setup(x => x.GetAllAsNoTracking()).Throws(new Exception());

            //Act
            bool result = await favoriteService.RemoveFromFavoritesAsync(userId, carId);

            //Assert
            Assert.That(result, Is.False);
        }

        //Test 7 - RemoveFromFavoritesAsync() should return false if the favorite is null

        [Test]
        public async Task Test07_RemoveFromFavoritesAsync_ShouldReturnFalse_NullFavorite()
        {
            //Arrange
            string userId = "1";
            Guid carId = Guid.NewGuid();
            List<Favorite> favorites = new List<Favorite>();
            favoriteRepositoryMock.Setup(x => x.GetAllAsNoTracking()).Returns(favorites.BuildMock());
            favoriteRepositoryMock.Setup(x => x.Remove(It.IsAny<Favorite>()))
                .Callback<Favorite>(favorite => favorites.Remove(favorite));
            favoriteRepositoryMock.Setup(x => x.SaveChangesAsync()).ReturnsAsync(1);
            //Act
            bool result = await favoriteService.RemoveFromFavoritesAsync(userId, carId);
            //Assert
            Assert.That(result, Is.False);
            Assert.That(favorites, Has.Count.EqualTo(0));
            favoriteRepositoryMock.Verify(x => x.Remove(It.IsAny<Favorite>()), Times.Never);
            favoriteRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
        }
    }
}
