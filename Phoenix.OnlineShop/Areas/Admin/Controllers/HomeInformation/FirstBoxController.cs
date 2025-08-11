using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Phoenix.Common.Utilities;
using Phoenix.Data.Repositories;
using Phoenix.Entities;
using Phoenix.ViewModels.AdminPanel.HomeInformation;
using X.PagedList;

namespace Phoenix.OnlineShop.Admin.Controllers
{
    [AllowAnonymous]
    [Area("Admin")]
    public class FirstBoxController : Controller
    {

        private readonly IRepository<FirstBox> _firstBoxRepository;
        private readonly IRepository<Product> _productRepository;

        public FirstBoxController(IRepository<FirstBox> firstBoxRepository,
                               IRepository<Product> productRepository)
        {
            _firstBoxRepository = firstBoxRepository;
            _productRepository = productRepository;
         
        }

        public async Task<IActionResult> Index()
        {

            var model = _firstBoxRepository.TableNoTracking
                                  .Where(t => t.IsDeleted == false)
                                  .Select(x => new GetAllFisrtBox()
                                  {
                                      Id = x.Id,
                                      Name = x.Product.PersianName,
                                      ImageName = x.Product.ProductMedias.First(p => p.IsDefault == true && p.IsImage == true).MediaName,
                                  });


            return View(model);

        }

        public async Task<IActionResult> Delete(int? id)
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var model = await _firstBoxRepository.TableNoTracking
                                       .FirstOrDefaultAsync(x => x.Id == id, HttpContext.RequestAborted);
            if (model != null)
            {
                model.IsDeleted = true;
                model.DeleteTime = DateTime.UtcNow;
                await _firstBoxRepository.UpdateAsync(model, cancellationToken);

            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> ShowProduct(int? page, string sort, string? searchString, int? pageSize)
        {


            var pageIndex = (page ?? 1) - 1;
            var recordsPerPage = pageSize ?? 10;
            bool ascending = true;

            ViewData["pageSize"] = recordsPerPage;
            int i = 1;
            var searchResult = false;
            if (searchString == null)
                searchResult = true;
            var model = _productRepository.TableNoTracking
                                  .Where(t => (t.PersianName.Contains(searchString)
                                  || searchResult)
                                  && t.IsDeleted == false
                                  )
                                  .Select(x => new GetAllProduct()
                                  {
                                      Id = x.Id,
                                      PersianName = x.PersianName,
                                      Code = x.Code,
                                      ImageName = x.ProductMedias.First(p => p.IsDefault == true && p.IsImage == true).MediaName,

                                  });

            int totalPostCount = model.Count();

            ViewData["searchString"] = searchString;

            if (sort == null)
            {
                sort = "Id";
            }

            if (sort.EndsWith("_Desc") == true)
            {
                ascending = false;
                sort = sort.Substring(0, sort.Length - 5);
            }

            model = model.OrderByField(sort, ascending);
            var tempModel = await model.ToListAsync();
            foreach (var item in tempModel)
            {
                item.RowNumber = i++;
            }
            model = tempModel.AsQueryable();
            model = model
                     .Skip(pageIndex * recordsPerPage)
                     .Take(recordsPerPage);

            var modelPagedList = new StaticPagedList<GetAllProduct>(model, pageIndex + 1, recordsPerPage, totalPostCount);
            return View(modelPagedList);

        }

        public async Task<IActionResult> AddToFirstBox(int? id)
        {

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddToFirstBox(int id, CancellationToken cancellationToken)
        {
            var model = _firstBoxRepository.TableNoTracking
                                                  .Where(t => t.IsDeleted == false);

            if (model.Count() == 3)
            {

                model = model.OrderByDescending(m => m.CreateDate);
                model.First().IsDeleted = true;
                await _firstBoxRepository.UpdateAsync(model.First(), cancellationToken);
            }

            var newFirstBox = new FirstBox
            {
                ProductId = id,
                CreateDate = DateTime.UtcNow,
                IsDeleted = false
            };

            await _firstBoxRepository.AddAsync(newFirstBox, cancellationToken);

            return RedirectToAction(nameof(ShowProduct));
        }
    }
}