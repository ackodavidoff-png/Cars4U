using System;
using System.Collections.Generic;
using System.Text;
using WebApplication1.Data.Models;
using WebApplication1.Services.Data.HomePage.Response;

namespace WebApplication1.Services.Core
{
    public interface IHomeService
    {
        IEnumerable<GetTop3CarsResponseModel> GetTop3CarsAsync();
    }
}
