using System;
using System.Collections.Generic;
using System.Text;
using WebApplication1.Data.Models;

namespace WebApplication1.Services.Data.HomePage.Response
{
    public class GetTop3CarsResponseModel
    {
        public WebApplication1.Data.Models.Car Car { get; set; }
        public int FavoriteCount { get; set; }
    }
}
