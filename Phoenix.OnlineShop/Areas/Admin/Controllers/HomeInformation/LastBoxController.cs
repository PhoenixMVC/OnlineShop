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
    public class LastBoxController : Controller
    {

        private readonly IRepository<LastBox> _lastBoxRepository;
        private readonly IRepository<Product> _productRepository;
 
        public LastBoxController(IRepository<LastBox> lastBoxRepository,
                               IRepository<Product> productRepository)
        {
            _lastBoxRepository = lastBoxRepository;
            _productRepository = productRepository;

        }

        public async Task<IActionResult> Index()
        {

            var model = _lastBoxRepository.TableNoTracking
                                  .Where(t => t.IsDeleted == false)
                                  .Select(x => new GetAllLastBox()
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
            var model = await _lastBoxRepository.TableNoTracking
                                       .FirstOrDefaultAsync(x => x.Id == id, HttpContext.RequestAborted);
            if (model != null)
            {
                model.IsDeleted = true;
                model.DeleteTime = DateTime.UtcNow;
                await _lastBoxRepository.UpdateAsync(model, cancellationToken);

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
                                  .Select(x => new GetAllProductForLastBox()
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

            var modelPagedList = new StaticPagedList<GetAllProductForLastBox>(model, pageIndex + 1, recordsPerPage, totalPostCount);
            return View(modelPagedList);

        }

        public async Task<IActionResult> AddToLastBox(int? id)
        {

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddToLastBox(int id, CancellationToken cancellationToken)
        {
            var model = _lastBoxRepository.TableNoTracking
                                                  .Where(t => t.IsDeleted == false);

            if (model.Count() == 6)
            {

                model = model.OrderByDescending(m => m.CreateDate);
                model.First().IsDeleted = true;
                await _lastBoxRepository.UpdateAsync(model.First(), cancellationToken);
            }

            var newLastBox = new LastBox
            {
                ProductId = id,
                CreateDate = DateTime.UtcNow,
                IsDeleted = false
            };

            await _lastBoxRepository.AddAsync(newLastBox, cancellationToken);

            return RedirectToAction(nameof(ShowProduct));
        }
    }
}