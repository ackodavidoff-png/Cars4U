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
    public class AdminServiceTests
    {
        private Mock<ITownRepository> townRepositoryMock;
        private Mock<IUserRepository> userRepositoryMock;
        private Mock<ICarRepository> carRepositoryMock;
        private Mock<IFavoriteRepository> favoriteRepositoryMock;
        private IAdminService adminService;
        [SetUp]
        public void Setup()
        {
            townRepositoryMock = new Mock<ITownRepository>();
            userRepositoryMock = new Mock<IUserRepository>();
            carRepositoryMock = new Mock<ICarRepository>();
            favoriteRepositoryMock = new Mock<IFavoriteRepository>();
            adminService = new AdminService(townRepositoryMock.Object, userRepositoryMock.Object, carRepositoryMock.Object, favoriteRepositoryMock.Object);
        }
        [Test]
        public void Test00_Positive()
        {
            Assert.Pass();
        }
        //Tests for the Town Manager page in the Admin panel
        //Tests for CreateTownAsync() method
        //Test 1 - CreateTownAsync() should return true if the town was created successfully
        [Test]
        public async Task Test01_CreateTownAsync_ShouldReturnTrue_Positive()
        {
            //Arrange
            string townName = "TestTown";
            townRepositoryMock.Setup(x => x.GetAllAsNoTracking()).Returns(new List<Town>().BuildMock());

            //Act
            bool result = await adminService.CreateTownAsync(townName);

            //Assert
            Assert.That(result, Is.True);
            townRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Town>()), Times.Once);
            townRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
        }

        //Test 2 - CreateTownAsync() should return false if the town already exists
        [Test]
        public async Task Test02_CreateTownAsync_ShouldReturnFalse_Negative()
        {
            //Arrange
            string townName = "TestTown";
            List<Town> towns = new List<Town>() { new Town() { Name = townName } };
            townRepositoryMock.Setup(x => x.GetAllAsNoTracking()).Returns(towns.BuildMock());

            //Act
            bool result = await adminService.CreateTownAsync(townName);

            //Assert
            Assert.That(result, Is.False);
            townRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Town>()), Times.Never);
            townRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
        }

        //Test 3 - CreateTownAsync() should return false if the town name is null or empty
        [Test]
        public async Task Test03_CreateTownAsync_ShouldReturnFalse_Negative()
        {
            //Arrange
            string townName = null;

            //Act
            bool result = await adminService.CreateTownAsync(townName);

            //Assert
            Assert.That(result, Is.False);
        }

        //Test 4 - CreateTownAsync() should return false if the town name is empty
        [Test]
        public async Task Test04_CreateTownAsync_ShouldReturnFalse_Negative()
        {
            //Arrange
            string townName = "";

            //Act
            bool result = await adminService.CreateTownAsync(townName);

            //Assert
            Assert.That(result, Is.False);
        }

        //Tests for DeleteTownAsync() method
        //Test 5 - DeleteTownAsync() should return true if the town was deleted successfully
        [Test]
        public async Task Test05_DeleteTownAsync_ShouldReturnTrue_Positive()
        {
            //Arrange
            int townId = 1;
            Town town = new Town() { Id = townId, Name = "TestTown" };
            townRepositoryMock.Setup(x => x.GetAllAsNoTracking()).Returns(new List<Town>() { town }.BuildMock());

            //Act
            bool result = await adminService.DeleteTownAsync(townId);

            //Assert
            Assert.That(result, Is.True);
            townRepositoryMock.Verify(x => x.Remove(It.IsAny<Town>()), Times.Once);
            townRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
        }

        //Test 6 - DeleteTownAsync() should return false if the town does not exist
        [Test]
        public async Task Test06_DeleteTownAsync_ShouldReturnFalse_Negative()
        {
            //Arrange
            int townId = 1; //Non-existing town ID
            townRepositoryMock.Setup(x => x.GetAllAsNoTracking()).Returns(new List<Town>().BuildMock());

            //Act
            bool result = await adminService.DeleteTownAsync(townId);

            //Assert
            Assert.That(result, Is.False);
            townRepositoryMock.Verify(x => x.Remove(It.IsAny<Town>()), Times.Never);
            townRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
        }

        //Test 7 - DeleteTownAsync() should return false if the town has associated users
        [Test]
        public async Task Test07_DeleteTownAsync_ShouldReturnFalse_Negative()
        {
            //Arrange
            int townId = 1;
            Town town = new Town() { Id = townId, Name = "TestTown", Users = new List<ApplicationUser>() { new ApplicationUser() { Id = "1", FirstName = "John", LastName = "Doe" } } };
            townRepositoryMock.Setup(x => x.GetAllAsNoTracking()).Returns(new List<Town>() { town }.BuildMock());

            //Act
            bool result = await adminService.DeleteTownAsync(townId);

            //Assert
            Assert.That(result, Is.False);
            townRepositoryMock.Verify(x => x.Remove(It.IsAny<Town>()), Times.Never);
            townRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
        }

        //Tests for EditTownNameAsync() method
        //Test 8 - EditTownNameAsync() should return true if the town name was edited successfully
        [Test]
        public async Task Test08_EditTownNameAsync_ShouldReturnTrue_Positive()
        {
            //Arrange
            int townId = 1;
            string newTownName = "NewTestTown";
            Town town = new Town() { Id = townId, Name = "TestTown" };
            townRepositoryMock.Setup(x => x.GetAllAsNoTracking()).Returns(new List<Town>() { town }.BuildMock());

            //Act
            bool result = await adminService.EditTownNameAsync(townId, newTownName);

            //Assert
            Assert.That(result, Is.True);
            Assert.That(town.Name, Is.EqualTo(newTownName));
            townRepositoryMock.Verify(x => x.Update(It.IsAny<Town>()), Times.Once);
            townRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
        }

        //Test 9 - EditTownNameAsync() should return false if the town does not exist
        [Test]
        public async Task Test09_EditTownNameAsync_ShouldReturnFalse_Negative()
        {
            //Arrange
            int townId = 1; //Non-existing town ID
            string newTownName = "NewTestTown";
            townRepositoryMock.Setup(x => x.GetAllAsNoTracking()).Returns(new List<Town>().BuildMock());

            //Act
            bool result = await adminService.EditTownNameAsync(townId, newTownName);

            //Assert
            Assert.That(result, Is.False);
            townRepositoryMock.Verify(x => x.Update(It.IsAny<Town>()), Times.Never);
            townRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
        }

        //Test 10 - EditTownNameAsync() should return false if the new town name is null or empty
        [Test]
        public async Task Test10_EditTownNameAsync_ShouldReturnFalse_Negative()
        {
            //Arrange
            int townId = 1;
            string newTownName = null;
            Town town = new Town() { Id = townId, Name = "TestTown" };
            townRepositoryMock.Setup(x => x.GetAllAsNoTracking()).Returns(new List<Town>() { town }.BuildMock());

            //Act
            bool result = await adminService.EditTownNameAsync(townId, newTownName);

            //Assert
            Assert.That(result, Is.False);
            townRepositoryMock.Verify(x => x.Update(It.IsAny<Town>()), Times.Never);
            townRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
        }

        //Test 11 - EditTownNameAsync() should return false if the new town name is empty
        [Test]
        public async Task Test11_EditTownNameAsync_ShouldReturnFalse_Negative()
        {
            //Arrange
            int townId = 1;
            string newTownName = "";
            Town town = new Town() { Id = townId, Name = "TestTown" };
            townRepositoryMock.Setup(x => x.GetAllAsNoTracking()).Returns(new List<Town>() { town }.BuildMock());

            //Act
            bool result = await adminService.EditTownNameAsync(townId, newTownName);

            //Assert
            Assert.That(result, Is.False);
            townRepositoryMock.Verify(x => x.Update(It.IsAny<Town>()), Times.Never);
            townRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
        }

        //Test 12 - EditTownNameAsync() should return false if the new town name already exists
        [Test]
        public async Task Test12_EditTownNameAsync_ShouldReturnFalse_Negative()
        {
            //Arrange
            int townId = 1;
            string newTownName = "ExistingTown";
            Town town = new Town() { Id = townId, Name = "TestTown" };
            Town existingTown = new Town() { Id = 2, Name = newTownName };
            townRepositoryMock.Setup(x => x.GetAllAsNoTracking()).Returns(new List<Town>() { town, existingTown }.BuildMock());

            //Act
            bool result = await adminService.EditTownNameAsync(townId, newTownName);

            //Assert
            Assert.That(result, Is.False);
            townRepositoryMock.Verify(x => x.Update(It.IsAny<Town>()), Times.Never);
            townRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
        }

        //Tests for GetAllTowns() method
        //Test 13 - GetAllTowns() should return all towns
        [Test]
        public async Task Test13_GetAllTowns_ShouldReturnAllTowns_Positive()
        {
            //Arrange
            List<Town> towns = new List<Town>()
            {
                new Town() { Id = 1, Name = "Sofia" },
                new Town() { Id = 2, Name = "Varna" },
                new Town() { Id = 3, Name = "Burgas" }
            };
            townRepositoryMock.Setup(x => x.GetAllAsNoTracking()).Returns(towns.BuildMock());

            //Act
            IEnumerable<Town> result = adminService.GetAllTowns();

            //Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Count(), Is.EqualTo(towns.Count));
            foreach (Town town in towns)
            {
                Assert.That(result.Any(t => t.Id == town.Id && t.Name == town.Name), Is.True);
            }
        }

        //Test 14 - GetAllTowns() should return an empty collection if there are no towns
        [Test]
        public async Task Test14_GetAllTowns_ShouldReturnEmptyCollection_Negative()
        {
            //Arrange
            List<Town> towns = new List<Town>();
            townRepositoryMock.Setup(x => x.GetAllAsNoTracking()).Returns(towns.BuildMock());

            //Act
            IEnumerable<Town> result = adminService.GetAllTowns();

            //Assert
            Assert.That(result, Is.Empty);
            Assert.That(result.Count(), Is.EqualTo(0));
            foreach (Town town in towns)
            {
                Assert.That(result.Any(t => t.Id == town.Id && t.Name == town.Name), Is.True);
            }
        }

        //Tests for GetTownByIdAsync() method
        //Test 15 - GetTownByIdAsync() should return the town if it exists
        [Test]
        public async Task Test15_GetTownByIdAsync_ShouldReturnTown_Positive()
        {
            //Arrange
            int townId = 1;
            Town town = new Town() { Id = townId, Name = "TestTown" };
            townRepositoryMock.Setup(x => x.GetAllAsNoTracking()).Returns(new List<Town>() { town }.BuildMock());

            //Act
            Town result = await adminService.GetTownByIdAsync(townId);

            //Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Id, Is.EqualTo(town.Id));
            Assert.That(result.Name, Is.EqualTo(town.Name));
        }

        //Test 16 - GetTownByIdAsync() should return null if the town does not exist
        [Test]
        public async Task Test16_GetTownByIdAsync_ShouldReturnNull_Negative()
        {
            //Arrange
            int townId = 1;
            townRepositoryMock.Setup(x => x.GetAllAsNoTracking()).Returns(new List<Town>().BuildMock());

            //Act
            Town result = await adminService.GetTownByIdAsync(townId);

            //Assert
            Assert.That(result, Is.Null);
        }

        //Tests for the Car Manager page in the Admin panel
        //Tests for DeleteCarAsync() method
        //Test 17 - DeleteCarAsync() should return true if the car was deleted successfully
        [Test]
        public async Task Test17_DeleteCarAsync_ShouldReturnTrue_Positive()
        {
            //Arrange
            Guid carId = Guid.NewGuid();
            Car car = new Car() { Id = carId, Brand = "Toyota", Model = "Camry" };
            carRepositoryMock.Setup(x => x.GetAllAsNoTracking()).Returns(new List<Car>() { car }.BuildMock());
            favoriteRepositoryMock.Setup(x => x.GetAllAsNoTracking()).Returns(new List<Favorite>().BuildMock());

            //Act
            bool result = await adminService.DeleteCarAsync(carId);

            //Assert
            Assert.That(result, Is.True);
            carRepositoryMock.Verify(x => x.Remove(It.IsAny<Car>()), Times.Once);
            carRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
        }

        //Test 18 - DeleteCarAsync() should return false if the car does not exist
        [Test]
        public async Task Test18_DeleteCarAsync_ShouldReturnFalse_Negative()
        {
            //Arrange
            Guid carId = Guid.NewGuid(); //Non-existing car ID
            carRepositoryMock.Setup(x => x.GetAllAsNoTracking()).Returns(new List<Car>().BuildMock());
            favoriteRepositoryMock.Setup(x => x.GetAllAsNoTracking()).Returns(new List<Favorite>().BuildMock());

            //Act
            bool result = await adminService.DeleteCarAsync(carId);

            //Assert
            Assert.That(result, Is.False);
        }

        //Test 19 - DeleteCarAsync() should return true and remove associated favorites if the car has associated favorites
        [Test]
        public async Task Test19_DeleteCarAsync_ShouldReturnTrueAndRemoveAssociatedFavorites_Positive()
        {
            //Arrange
            Guid carId = Guid.NewGuid();
            Car car = new Car() { Id = carId, Brand = "Toyota", Model = "Camry" };
            Favorite favorite1 = new Favorite() { UserId = "1", CarId = carId };
            Favorite favorite2 = new Favorite() { UserId = "2", CarId = carId };
            List<Favorite> favorites = new List<Favorite>() { favorite1, favorite2 };
            carRepositoryMock.Setup(x => x.GetAllAsNoTracking()).Returns(new List<Car>() { car }.BuildMock());
            favoriteRepositoryMock.Setup(x => x.GetAllAsNoTracking()).Returns(favorites.BuildMock());

            //Act
            bool result = await adminService.DeleteCarAsync(carId);

            //Assert
            Assert.That(result, Is.True);
            carRepositoryMock.Verify(x => x.Remove(It.IsAny<Car>()), Times.Once);
            carRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
            favoriteRepositoryMock.Verify(x => x.RemoveRange(It.IsAny<IEnumerable<Favorite>>()), Times.Once);
        }

        //Test 20 - DeleteCarAsync() should return false if the car has associated favorites but the car does not exist
        [Test]
        public async Task Test20_DeleteCarAsync_ShouldReturnFalseIfCarHasAssociatedFavoritesButCarDoesNotExist_Negative()
        {
            //Arrange
            Guid carId = Guid.NewGuid(); //Non-existing car ID
            Favorite favorite1 = new Favorite() { UserId = "1", CarId = carId };
            Favorite favorite2 = new Favorite() { UserId = "2", CarId = carId };
            List<Favorite> favorites = new List<Favorite>() { favorite1, favorite2 };
            carRepositoryMock.Setup(x => x.GetAllAsNoTracking()).Returns(new List<Car>().BuildMock());
            favoriteRepositoryMock.Setup(x => x.GetAllAsNoTracking()).Returns(favorites.BuildMock());

            //Act
            bool result = await adminService.DeleteCarAsync(carId);

            //Assert
            Assert.That(result, Is.False);
            carRepositoryMock.Verify(x => x.Remove(It.IsAny<Car>()), Times.Never);
            carRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
            favoriteRepositoryMock.Verify(x => x.RemoveRange(It.IsAny<IEnumerable<Favorite>>()), Times.Never);
        }

        //Tests for GetAllCars() method
        //Test 21 - GetAllCars() should return all cars
        [Test]
        public async Task Test21_GetAllCars_ShouldReturnAllCars_Positive()
        {
            //Arrange
            List<Car> cars = new List<Car>()
            {
                new Car() { Id = Guid.NewGuid(), Brand = "Toyota", Model = "Camry" },
                new Car() { Id = Guid.NewGuid(), Brand = "Honda", Model = "Civic" },
                new Car() { Id = Guid.NewGuid(), Brand = "Ford", Model = "Focus" }
            };
            carRepositoryMock.Setup(x => x.GetAllAsNoTracking()).Returns(cars.BuildMock());

            //Act
            IEnumerable<Car> result = adminService.GetAllCars();

            //Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Count(), Is.EqualTo(cars.Count));
            foreach (Car car in cars)
            {
                Assert.That(result.Any(c => c.Id == car.Id && c.Brand == car.Brand && c.Model == car.Model), Is.True);
            }
        }

        //Test 22 - GetAllCars() should return an empty collection if there are no cars
        [Test]
        public async Task Test22_GetAllCars_ShouldReturnEmptyCollection_Negative()
        {
            //Arrange
            List<Car> cars = new List<Car>();
            carRepositoryMock.Setup(x => x.GetAllAsNoTracking()).Returns(cars.BuildMock());

            //Act
            IEnumerable<Car> result = adminService.GetAllCars();

            //Assert
            Assert.That(result, Is.Empty);
            Assert.That(result.Count(), Is.EqualTo(0));
        }

        //Tests for GetCarByIdAsync() method
        //Test 23 - GetCarByIdAsync() should return the car if it exists
        [Test]
        public async Task Test23_GetCarByIdAsync_ShouldReturnCar_Positive()
        {
            //Arrange
            Guid carId = Guid.NewGuid();
            Car car = new Car() { Id = carId, Brand = "Toyota", Model = "Camry" };
            carRepositoryMock.Setup(x => x.GetAllAsNoTracking()).Returns(new List<Car>() { car }.BuildMock());

            //Act
            Car result = await adminService.GetCarByIdAsync(carId);

            //Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Id, Is.EqualTo(car.Id));
            Assert.That(result.Brand, Is.EqualTo(car.Brand));
            Assert.That(result.Model, Is.EqualTo(car.Model));
        }

        //Test 24 - GetCarByIdAsync() should return null if the car does not exist
        [Test]
        public async Task Test24_GetCarByIdAsync_ShouldReturnNull_Negative()
        {
            //Arrange
            Guid carId = Guid.NewGuid(); //Non-existing car ID
            carRepositoryMock.Setup(x => x.GetAllAsNoTracking()).Returns(new List<Car>().BuildMock());

            //Act
            Car result = await adminService.GetCarByIdAsync(carId);

            //Assert
            Assert.That(result, Is.Null);
        }

        //Tests for the User Manager page in the Admin panel
        //Tests for DeleteUserAsync() method
        //Test 25 - DeleteUserAsync() should return true if the user was deleted successfully
        [Test]
        public async Task Test25_DeleteUserAsync_ShouldReturnTrue_Positive()
        {
            //Arrange
            string userId = "1";
            ApplicationUser user = new ApplicationUser() { Id = userId, FirstName = "John", LastName = "Doe" };
            List<ApplicationUser> users = new List<ApplicationUser>() { user };
            userRepositoryMock.Setup(x => x.Remove(It.IsAny<ApplicationUser>()))
                .Callback<ApplicationUser>(removedUser => users.Remove(removedUser));
            userRepositoryMock.Setup(x => x.SaveChangesAsync()).ReturnsAsync(1);
            userRepositoryMock.Setup(x => x.GetAllAsNoTracking()).Returns(users.BuildMock());
            carRepositoryMock.Setup(x => x.GetAllAsNoTracking()).Returns(new List<Car>().BuildMock());

            //Act
            bool result = await adminService.DeleteUserAsync(userId);

            //Assert
            Assert.That(result, Is.True);
            Assert.That(users.Count, Is.EqualTo(0));
            userRepositoryMock.Verify(x => x.Remove(It.IsAny<ApplicationUser>()), Times.Once);
            userRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
        }

        //Test 26 - DeleteUserAsync() should return false if the user does not exist
        [Test]
        public async Task Test26_DeleteUserAsync_ShouldReturnFalse_Negative()
        {
            //Arrange
            string userId = "1";
            List<ApplicationUser> users = new List<ApplicationUser>();
            userRepositoryMock.Setup(x => x.Remove(It.IsAny<ApplicationUser>()))
                .Callback<ApplicationUser>(removedUser => users.Remove(removedUser));
            userRepositoryMock.Setup(x => x.SaveChangesAsync()).ReturnsAsync(1);
            userRepositoryMock.Setup(x => x.GetAllAsNoTracking()).Returns(users.BuildMock());
            carRepositoryMock.Setup(x => x.GetAllAsNoTracking()).Returns(new List<Car>().BuildMock());

            //Act
            bool result = await adminService.DeleteUserAsync(userId);

            //Assert
            Assert.That(result, Is.False);
            Assert.That(users.Count, Is.EqualTo(0));
        }

        //Test 27 - DeleteUserAsync() should return true and remove associated cars if the user has associated cars
        [Test]
        public async Task Test27_DeleteUserAsync_ShouldReturnTrueAndRemoveAssociatedCars_Positive()
        {
            //Arrange
            string userId = "1";
            ApplicationUser user = new ApplicationUser() { Id = userId, FirstName = "John", LastName = "Doe" };

            Car car1 = new Car() { Id = Guid.NewGuid(), Brand = "Toyota", Model = "Camry", SellerId = userId };
            Car car2 = new Car() { Id = Guid.NewGuid(), Brand = "Honda", Model = "Civic", SellerId = userId };

            List<Car> cars = new List<Car>() { car1, car2 };
            List<ApplicationUser> users = new List<ApplicationUser>() { user };

            userRepositoryMock.Setup(x => x.Remove(It.IsAny<ApplicationUser>()))
                .Callback<ApplicationUser>(removedUser => users.Remove(removedUser));
            userRepositoryMock.Setup(x => x.SaveChangesAsync()).ReturnsAsync(1);
            userRepositoryMock.Setup(x => x.GetAllAsNoTracking()).Returns(users.BuildMock());
            carRepositoryMock.Setup(x => x.GetAllAsNoTracking()).Returns(cars.BuildMock());
            carRepositoryMock.Setup(x => x.RemoveRange(It.IsAny<IEnumerable<Car>>()))
                .Callback<IEnumerable<Car>>(removedCars =>
                {
                    foreach (Car removedCar in removedCars.ToList())
                    {
                        cars.Remove(removedCar);
                    }
                });
            carRepositoryMock.Setup(x => x.SaveChangesAsync()).ReturnsAsync(1);

            //Act
            bool result = await adminService.DeleteUserAsync(userId);

            //Assert
            Assert.That(result, Is.True);
            Assert.That(users.Count, Is.EqualTo(0));
            Assert.That(cars.Count, Is.EqualTo(0));

            userRepositoryMock.Verify(x => x.Remove(It.IsAny<ApplicationUser>()), Times.Once);
            userRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
            carRepositoryMock.Verify(x => x.RemoveRange(It.IsAny<IEnumerable<Car>>()), Times.Once);
        }

        //Test 28 - DeleteUserAsync() should return false if the user has associated cars but the user does not exist
        [Test]
        public async Task Test28_DeleteUserAsync_ShouldReturnFalseIfUserHasAssociatedCarsButUserDoesNotExist_Negative()
        {
            //Arrange
            string userId = "1"; //Non-existing user ID
            Car car1 = new Car() { Id = Guid.NewGuid(), Brand = "Toyota", Model = "Camry", SellerId = userId };
            Car car2 = new Car() { Id = Guid.NewGuid(), Brand = "Honda", Model = "Civic", SellerId = userId };

            List<Car> cars = new List<Car>() { car1, car2 };
            List<ApplicationUser> users = new List<ApplicationUser>();

            userRepositoryMock.Setup(x => x.Remove(It.IsAny<ApplicationUser>()))
                .Callback<ApplicationUser>(removedUser => users.Remove(removedUser));
            userRepositoryMock.Setup(x => x.SaveChangesAsync()).ReturnsAsync(1);
            userRepositoryMock.Setup(x => x.GetAllAsNoTracking()).Returns(users.BuildMock());
            carRepositoryMock.Setup(x => x.GetAllAsNoTracking()).Returns(cars.BuildMock());
            carRepositoryMock.Setup(x => x.RemoveRange(It.IsAny<IEnumerable<Car>>()))
                .Callback<IEnumerable<Car>>(removedCars =>
                {
                    foreach (Car removedCar in removedCars.ToList())
                    {
                        cars.Remove(removedCar);
                    }
                });
            carRepositoryMock.Setup(x => x.SaveChangesAsync()).ReturnsAsync(1);

            //Act
            bool result = await adminService.DeleteUserAsync(userId);
            //Assert

            Assert.That(result, Is.False);
            Assert.That(users.Count, Is.EqualTo(0));
            Assert.That(cars.Count, Is.EqualTo(2));

            userRepositoryMock.Verify(x => x.Remove(It.IsAny<ApplicationUser>()), Times.Never);
            userRepositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
            carRepositoryMock.Verify(x => x.RemoveRange(It.IsAny<IEnumerable<Car>>()), Times.Never);
        }

        //Tests for GetAllUsers() method
        //Test 29 - GetAllUsers() should return all users
        [Test]
        public async Task Test29_GetAllUsers_ShouldReturnAllUsers_Positive()
        {
            //Arrange
            List<ApplicationUser> users = new List<ApplicationUser>()
            {
                new ApplicationUser() { Id = "1", FirstName = "John", LastName = "Doe" },
                new ApplicationUser() { Id = "2", FirstName = "Jane", LastName = "Smith" },
                new ApplicationUser() { Id = "3", FirstName = "Bob", LastName = "Johnson" }
            };
            userRepositoryMock.Setup(x => x.GetAllAsNoTracking()).Returns(users.BuildMock());

            //Act
            IEnumerable<ApplicationUser> result = adminService.GetAllUsers();

            //Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Count(), Is.EqualTo(users.Count));
            foreach (ApplicationUser user in users)
            {
                Assert.That(result.Any(u => u.Id == user.Id && u.FirstName == user.FirstName && u.LastName == user.LastName), Is.True);
            }
        }

        //Test 30 - GetAllUsers() should return an empty collection if there are no users
        [Test]
        public async Task Test30_GetAllUsers_ShouldReturnEmptyCollection_Negative()
        {
            //Arrange
            List<ApplicationUser> users = new List<ApplicationUser>();
            userRepositoryMock.Setup(x => x.GetAllAsNoTracking()).Returns(users.BuildMock());

            //Act
            IEnumerable<ApplicationUser> result = adminService.GetAllUsers();

            //Assert
            Assert.That(result, Is.Empty);
            Assert.That(result.Count(), Is.EqualTo(0));
        }

        //Tests for GetUserByIdAsync() method
        //Test 31 - GetUserByIdAsync() should return the user if it exists
        [Test]
        public async Task Test31_GetUserByIdAsync_ShouldReturnUser_Positive()
        {
            //Arrange
            string userId = "1";
            ApplicationUser user = new ApplicationUser() { Id = userId, FirstName = "John", LastName = "Doe" };
            userRepositoryMock.Setup(x => x.GetAllAsNoTracking()).Returns(new List<ApplicationUser>() { user }.BuildMock());

            //Act
            ApplicationUser result = await adminService.GetUserByIdAsync(userId);

            //Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Id, Is.EqualTo(user.Id));
            Assert.That(result.FirstName, Is.EqualTo(user.FirstName));
            Assert.That(result.LastName, Is.EqualTo(user.LastName));
        }

        //Test 32 - GetUserByIdAsync() should return null if the user does not exist
        [Test]
        public async Task Test32_GetUserByIdAsync_ShouldReturnNull_Negative()
        {
            //Arrange
            string userId = "1"; //Non-existing user ID
            userRepositoryMock.Setup(x => x.GetAllAsNoTracking()).Returns(new List<ApplicationUser>().BuildMock());

            //Act
            ApplicationUser result = await adminService.GetUserByIdAsync(userId);

            //Assert
            Assert.That(result, Is.Null);
        }
    }
}
