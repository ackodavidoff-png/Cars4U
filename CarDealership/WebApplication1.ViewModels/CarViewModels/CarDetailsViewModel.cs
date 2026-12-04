using WebApplication1.Data.Models;

namespace WebApplication1.ViewModels.CarViewModels
{
    public class CarDetailsViewModel
    {
        public Car Car { get; set; }
        public int FavoriteCount { get; set; }
        public bool IsFavorite { get; set; }
    }
}

