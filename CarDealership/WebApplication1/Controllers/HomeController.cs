using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebApplication1.Data;
using WebApplication1.Data.Models;
using static WebApplication1.GCommon.ApplicationConstants;
using WebApplication1.ViewModels;
using WebApplication1.ViewModels.HomePageViewModels;
using WebApplication1.Services.Data.HomePage.Response;
using WebApplication1.Services.Core;

namespace WebApplication1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext context;
        private readonly IHomeService homeService;
        public HomeController(ApplicationDbContext context, IHomeService homeService)
        {
            this.context = context;
            this.homeService = homeService;
        }
        public IActionResult Index()
        {
            IEnumerable<GetTop3CarsResponseModel> responseModel = homeService.GetTop3CarsAsync();
            IEnumerable<Top3CarsViewModel> viewModel = responseModel
                .Select(c => new Top3CarsViewModel
                {
                    Id = c.Car.Id,
                    Image = c.Car.Image,
                    Brand = c.Car.Brand,
                    Model = c.Car.Model,
                    Price = c.Car.Price,
                    FavoriteCount = c.FavoriteCount
                });
            return View(viewModel);
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult About()
        {
            return View();
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error(int? statusCode)
        {
            ViewData["RequestId"] = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
            switch (statusCode)
            {
                case StatusCodes.Status400BadRequest:
                    return View("BadRequest");
                case StatusCodes.Status401Unauthorized:
                    return View("Unauthorized");
                case StatusCodes.Status403Forbidden:
                    return View("Forbidden");
                case StatusCodes.Status404NotFound:
                    return View("NotFound");
                case StatusCodes.Status500InternalServerError:
                    return View("InternalServerError");
            }
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
