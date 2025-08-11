using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Phoenix.Data.Repositories;
using Phoenix.Entities;
using Phoenix.ViewModels.WebSite.HomePage;
using Phoenix.ViewModels.WebSite.Product;
using System.Linq.Dynamic.Core;

namespace Phoenix.OnlineShop.Controllers
{

    public class HomeController : Controller
    {

        private readonly IRepository<Product> _productRepository;
        private readonly IRepository<FirstBox> _firstBoxRepository;
        public HomeController(IRepository<Product> productRepository, IRepository<FirstBox> firstBoxRepository)
        {
            _productRepository = productRepository;
            _firstBoxRepository = firstBoxRepository;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Index()
        {
            var dateNow = DateTime.Now;
            ShowIndex indexViewModel = new ShowIndex();

            var model = _productRepository.TableNoTracking
                                          .Where(c => c.IsDeleted == false && c.IsExist == true)
                                          .Select(x => new HomeProduct()
                                          {
                                              Id = x.Id,
                                              PersianName = x.PersianName,
                                              Code = x.Code,
                                              ImageName = (x.ProductMedias.FirstOrDefault(p => p.IsDefault == true && p.IsImage == true) == null) ?
                                                           x.ProductMedias.FirstOrDefault().MediaName :
                                                           x.ProductMedias.FirstOrDefault(p => p.IsDefault == true).MediaName,

                                              Price = x.Prices.Where(p => p.IsDeleted == false)
                                                       .OrderByDescending(p => p.SalesPrice)
                                                       .Select(x => x.SalesPrice)
                                                       .FirstOrDefault(),

                                              DiscountType=(x.Prices.Where(p => p.IsDeleted == false)
                                                       .OrderByDescending(p => p.SalesPrice)
                                                       .FirstOrDefault().PriceDiscounts.Count()>0)?
                                                        x.Prices.Where(p => p.IsDeleted == false)
                                                       .OrderByDescending(p => p.SalesPrice)
                                                       .FirstOrDefault().PriceDiscounts.FirstOrDefault(d=>d.IsDeleted==false).Discount.Value:0
  
                                          });

            indexViewModel.NewProducts = model.OrderByDescending(m=>m.Id).Take(8);

            indexViewModel.FirstProducts=_firstBoxRepository.TableNoTracking.Where(t=>t.IsDeleted==false)
                .Select(x => new HomeProduct()
                {
                    Id = x.Id,
                    PersianName = x.Product.PersianName,
                    Code = x.Product.Code,
                    ImageName = (x.Product.ProductMedias.FirstOrDefault(p => p.IsDefault == true && p.IsImage == true) == null) ?
                                                           x.Product.ProductMedias.FirstOrDefault().MediaName :
                                                           x.Product.ProductMedias.FirstOrDefault(p => p.IsDefault == true).MediaName,

                    Price = x.Product.Prices.Where(p => p.IsDeleted == false)
                                                       .OrderByDescending(p => p.SalesPrice)
                                                       .Select(x => x.SalesPrice)
                                                       .FirstOrDefault(),

                    DiscountType = (x.Product.Prices.Where(p => p.IsDeleted == false)
                                                       .OrderByDescending(p => p.SalesPrice)
                                                       .FirstOrDefault().PriceDiscounts.Count() > 0) ?
                                                        x.Product.Prices.Where(p => p.IsDeleted == false)
                                                       .OrderByDescending(p => p.SalesPrice)
                                                       .FirstOrDefault().PriceDiscounts.FirstOrDefault(d => d.IsDeleted == false).Discount.Value : 0

                });
            indexViewModel.LastProducts = _firstBoxRepository.TableNoTracking.Where(t => t.IsDeleted == false)
                .Select(x => new HomeProduct()
                {
                    Id = x.Id,
                    PersianName = x.Product.PersianName,
                    Code = x.Product.Code,
                    ImageName = (x.Product.ProductMedias.FirstOrDefault(p => p.IsDefault == true && p.IsImage == true) == null) ?
                                                           x.Product.ProductMedias.FirstOrDefault().MediaName :
                                                           x.Product.ProductMedias.FirstOrDefault(p => p.IsDefault == true).MediaName,

                    Price = x.Product.Prices.Where(p => p.IsDeleted == false)
                                                       .OrderByDescending(p => p.SalesPrice)
                                                       .Select(x => x.SalesPrice)
                                                       .FirstOrDefault(),

                    DiscountType = (x.Product.Prices.Where(p => p.IsDeleted == false)
                                                       .OrderByDescending(p => p.SalesPrice)
                                                       .FirstOrDefault().PriceDiscounts.Count() > 0) ?
                                                        x.Product.Prices.Where(p => p.IsDeleted == false)
                                                       .OrderByDescending(p => p.SalesPrice)
                                                       .FirstOrDefault().PriceDiscounts.FirstOrDefault(d => d.IsDeleted == false).Discount.Value : 0

                });
            return View(indexViewModel);
        }


    }

}