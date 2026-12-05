using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Text;
using WebApplication1.Data.Models;
using WebApplication1.Data.Repository.Contracts;
using WebApplication1.Services.Core;
using WebApplication1.Services.Data.HomePage.Response;
using static WebApplication1.GCommon.ApplicationConstants;

namespace WebApplication1.Services
{
    public class HomeService : IHomeService
    {
        private readonly ICarRepository carRepository;
        private readonly IFavoriteRepository favoriteRepository;
        public HomeService(ICarRepository carRepository, IFavoriteRepository favoriteRepository)
        {
            this.carRepository = carRepository;
            this.favoriteRepository = favoriteRepository;
        }
        public IEnumerable<GetTop3CarsResponseModel> GetTop3CarsAsync()
        {
            IEnumerable<GetTop3CarsResponseModel> top3Cars = carRepository.GetAllAsNoTracking()
                .Select(c => new GetTop3CarsResponseModel
                {
                    Car = c,
                    FavoriteCount = favoriteRepository.GetAllAsNoTracking().Count(f => f.CarId == c.Id)
                })
                .Take(TopEntitiesCount)
                .OrderByDescending(c => c.FavoriteCount);
            return top3Cars;
        }
    }
}
