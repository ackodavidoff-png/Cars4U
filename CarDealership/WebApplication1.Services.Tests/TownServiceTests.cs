using MockQueryable;
using Moq;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using WebApplication1.Data.Models;
using WebApplication1.Data.Repository.Contracts;
using WebApplication1.Services.Core;

namespace WebApplication1.Services.Tests
{
    [TestFixture]
    public class TownServiceTests
    {
        private Mock<ITownRepository> townRepositoryMock;
        private Mock<ICarRepository> carRepositoryMock;
        private ITownService townService;
        [SetUp]
        public void Setup()
        {
            townRepositoryMock = new Mock<ITownRepository>();
            carRepositoryMock = new Mock<ICarRepository>();
            townService = new TownService(townRepositoryMock.Object, carRepositoryMock.Object);
        }
        [Test]
        public void Test00_Positive()
        {
            Assert.Pass();
        }

        //Tests for GetAllCarsFromTown() method
        //Test 1 - GetAllCarsFromTown() should return all cars from the specified town
        [Test]
        public void Test01_GetAllCarsFromTown_ShouldReturnAllCarsFromTown_Positive()
        {
            //Arrange
            int townId = 1;
            List<Car> cars = new List<Car>()
            {
                new Car() { Id = Guid.NewGuid(), Brand = "Toyota", Model = "Camry", Seller = new ApplicationUser() { TownId = townId } },
                new Car() { Id = Guid.NewGuid(), Brand = "Honda", Model = "Civic", Seller = new ApplicationUser() { TownId = townId } }
            };
            IQueryable<Car> carsMock = cars.AsQueryable();
            carRepositoryMock.Setup(x => x.GetAllAsNoTracking()).Returns(carsMock);
            //Act
            IQueryable<Car> result = townService.GetAllCarsFromTown(townId);
            //Assert
            Assert.That(cars.Count, Is.EqualTo(result.Count()));
            foreach (Car car in cars)
            {
                Assert.That(result.Any(c => c.Id == car.Id && c.Brand == car.Brand && c.Model == car.Model && c.Seller.TownId == car.Seller.TownId), Is.True);
            }
        }

        //Test 2 - GetAllCarsFromTown() should return an empty list if there are no cars from the specified town
        [Test]
        public void Test02_GetAllCarsFromTown_ShouldReturnEmptyList_Negative()
        {
            //Arrange
            int townId = 1;
            List<Car> cars = new List<Car>(); // Empty list of cars
            IQueryable<Car> carsMock = cars.AsQueryable();
            carRepositoryMock.Setup(x => x.GetAllAsNoTracking()).Returns(carsMock);
            //Act
            IQueryable<Car> result = townService.GetAllCarsFromTown(townId);
            //Assert
            Assert.That(result.Count(), Is.EqualTo(0));
        }

        //Tests for GetTownDetailsAsync() method
        //Test 3 - GetTownDetailsAsync() should return the town details for the specified town id
        [Test]
        public async Task Test03_GetTownDetailsAsync_ShouldReturnTownDetails_Positive()
        {
            //Arrange
            int townId = 1;
            List<Town> towns = new List<Town>()
            {
                new Town() { Id = townId, Name = "Test Town", Users = new List<ApplicationUser>() }
            };
            Town town = towns.FirstOrDefault(t => t.Id == townId);
            IQueryable<Town> townsMock = towns.BuildMock();
            townRepositoryMock.Setup(x => x.GetAllAsNoTracking()).Returns(townsMock);
            //Act
            Town result = await townService.GetTownDetailsAsync(townId);
            //Assert
            Assert.That(result.Id, Is.EqualTo(town.Id));
            Assert.That(result.Name, Is.EqualTo(town.Name));
            Assert.That(result.Users.Count, Is.EqualTo(town.Users.Count));
        }

        //Test 4 - GetTownDetailsAsync() should return null if the specified town id does not exist
        [Test]
        public async Task Test04_GetTownDetailsAsync_ShouldReturnNull_Negative()
        {
            //Arrange
            int townId = 1; // Town id that does not exist
            List<Town> towns = new List<Town>(); // Empty list of towns
            IQueryable<Town> townsMock = towns.BuildMock();
            townRepositoryMock.Setup(x => x.GetAllAsNoTracking()).Returns(townsMock);
            //Act
            Town result = await townService.GetTownDetailsAsync(townId);
            //Assert
            Assert.That(result, Is.Null);
        }

        //Tests for GetTownsAsync() method
        //Test 5 - GetTownsAsync() should return all towns
        [Test]
        public async Task Test05_GetTownsAsync_ShouldReturnAllTowns_Positive()
        {
            //Arrange
            List<Town> towns = new List<Town>()
            {
                new Town() { Id = 1, Name = "Test Town 1", Users = new List<ApplicationUser>() },
                new Town() { Id = 2, Name = "Test Town 2", Users = new List<ApplicationUser>() }
            };
            IQueryable<Town> townsMock = towns.BuildMock();
            townRepositoryMock.Setup(x => x.GetAll()).Returns(townsMock);
            //Act
            IEnumerable<Town> result = await townService.GetTownsAsync();
            //Assert
            Assert.That(towns.Count, Is.EqualTo(result.Count()));
            foreach (Town town in towns)
            {
                Assert.That(result.Any(t => t.Id == town.Id && t.Name == town.Name && t.Users.Count == town.Users.Count), Is.True);
            }
        }

        //Test 6 - GetTownsAsync() should return an empty list if there are no towns in the database
        [Test]
        public async Task Test06_GetTownsAsync_ShouldReturnEmptyList_Negative()
        {
            //Arrange
            List<Town> towns = new List<Town>(); // Empty list of towns
            IQueryable<Town> townsMock = towns.BuildMock();
            townRepositoryMock.Setup(x => x.GetAll()).Returns(townsMock);
            //Act
            IEnumerable<Town> result = await townService.GetTownsAsync();
            //Assert
            Assert.That(result.Count(), Is.EqualTo(0));
        }
    }
}
