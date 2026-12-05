using Moq;
using System;
using System.Collections.Generic;
using System.Text;
using WebApplication1.Data.Models;
using WebApplication1.Data.Repository.Contracts;

namespace WebApplication1.Services.Tests
{
    [TestFixture]
    public class HomeServiceTests
    {
        [Test]
        public void Test00_Positive()
        {
            Assert.Pass();
        }

        //Tests for GetTop3Cars() method
        //Test 01: GetTop3Cars() should return top 3 cars ordered by favorite count in descending order

        [Test]
        public void Test01_GetTop3Cars_ShouldReturnTop3CarsOrderedByFavoriteCountDescending()
        {
            // Arrange
            var carRepositoryMock = new Mock<ICarRepository>();
            var favoriteRepositoryMock = new Mock<IFavoriteRepository>();
            var cars = new List<Car>
            {
                new Car { Id = Guid.NewGuid(), Brand = "Car 1" },
                new Car { Id = Guid.NewGuid(), Brand = "Car 2" },
                new Car { Id = Guid.NewGuid(), Brand = "Car 3" },
                new Car { Id = Guid.NewGuid(), Brand = "Car 4" }
            };
            var favorites = new List<Favorite>
            {
                new Favorite { CarId = cars[0].Id },
                new Favorite { CarId = cars[0].Id },
                new Favorite { CarId = cars[1].Id },
                new Favorite { CarId = cars[2].Id },
                new Favorite { CarId = cars[2].Id },
                new Favorite { CarId = cars[2].Id }
            };
            carRepositoryMock.Setup(r => r.GetAllAsNoTracking()).Returns(cars.AsQueryable());
            favoriteRepositoryMock.Setup(r => r.GetAllAsNoTracking()).Returns(favorites.AsQueryable());
            var homeService = new HomeService(carRepositoryMock.Object, favoriteRepositoryMock.Object);
            // Act
            var result = homeService.GetTop3Cars().ToList();
            // Assert
            Assert.That(result.Count, Is.EqualTo(3));
            Assert.That(result[0].FavoriteCount, Is.EqualTo(3)); // Car 3 has the most favorites
            Assert.That(result[1].FavoriteCount, Is.EqualTo(2)); // Car 1 has the second most favorites
            Assert.That(result[2].FavoriteCount, Is.EqualTo(1)); // Car 2 has the least favorites among top 3
        }

        //Test 02: GetTop3Cars() should return an empty list when there are no cars in the repository
        [Test]
        public void Test02_GetTop3Cars_ShouldReturnEmptyListWhenNoCars()
        {
            // Arrange
            var carRepositoryMock = new Mock<ICarRepository>();
            var favoriteRepositoryMock = new Mock<IFavoriteRepository>();
            carRepositoryMock.Setup(r => r.GetAllAsNoTracking()).Returns(new List<Car>().AsQueryable());
            favoriteRepositoryMock.Setup(r => r.GetAllAsNoTracking()).Returns(new List<Favorite>().AsQueryable());
            var homeService = new HomeService(carRepositoryMock.Object, favoriteRepositoryMock.Object);
            // Act
            var result = homeService.GetTop3Cars().ToList();
            // Assert
            Assert.That(result.Count, Is.EqualTo(0));
        }
    }
}
