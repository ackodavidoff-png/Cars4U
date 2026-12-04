using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebApplication1.Data;
using WebApplication1.Data.Models;
using static WebApplication1.GCommon.ApplicationConstants;
using WebApplication1.ViewModels;
using WebApplication1.ViewModels.HomePageViewModels;

namespace WebApplication1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext context;
        public HomeController(ApplicationDbContext context)
        {
            this.context = context;
        }
        public IActionResult Index()
        {
            IEnumerable<Top3CarsViewModel> top3Cars = context.Cars
                .Select(c => new Top3CarsViewModel
                {
                    Id = c.Id,
                    Image = c.Image,
                    Brand = c.Brand,
                    Model = c.Model,
                    Price = c.Price,
                    FavoriteCount = context.Favorites.Count(f => f.CarId == c.Id)
                })
                .Take(TopEntitiesCount)
                .OrderByDescending(c => c.FavoriteCount);
            return View(top3Cars);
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
