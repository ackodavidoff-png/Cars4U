using System;
using System.Collections.Generic;
using System.Text;

namespace WebApplication1.ViewModels.HomePageViewModels
{
    public class Top3CarsViewModel
    {
        public Guid Id { get; set; }
        public byte[]? Image { get; set; }
        public string Brand { get; set; } = null!;
        public string Model { get; set; } = null!;
        public double Price { get; set; }
        public int FavoriteCount { get; set; }
    }
}
