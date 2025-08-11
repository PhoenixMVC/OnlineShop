using Microsoft.AspNetCore.Mvc;
using Phoenix.Data.Repositories;
using Phoenix.Entities;
using System.Linq.Dynamic.Core;

namespace Phoenix.OnlineShop.Controllers
{

    public class CommonController : Controller
    {
        private readonly IRepository<City> _cityRepository;
        public CommonController(IRepository<City> cityRepository)
        {
            _cityRepository = cityRepository;

        }

        [HttpGet]
        public JsonResult GetCitiesByProvince(int provinceId)
        {
            var cities = _cityRepository.TableNoTracking
                .Where(c => c.ProvinceId == provinceId)
                .Select(c => new { c.Id, c.Name })
                .ToList();

            cities.Insert(0, new { Id = 0, Name = "--شهر خود را انتخاب کنید--" });

            return Json(cities);
        }


    }

}