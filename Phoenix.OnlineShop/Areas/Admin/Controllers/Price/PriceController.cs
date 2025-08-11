using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Phoenix.Common.Utilities;
using Phoenix.Data.Repositories;
using Phoenix.Entities;
using Phoenix.ViewModels.AdminPanel.Price;
using X.PagedList;

namespace Phoenix.OnlineShop.Admin.Controllers
{
    [AllowAnonymous]
    [Area("Admin")]
    public class PriceController : Controller
    {

        private readonly IRepository<Price> _priceRepository;
        private readonly IRepository<Product> _productRepository;
        private readonly IRepository<Option> _optionRepository;
        private readonly IRepository<OptionValue> _optionValueRepository;
        public PriceController(IRepository<Price> priceRepository,
                               IRepository<Product> productRepository,
                               IRepository<Option> optionRepository,
                               IRepository<OptionValue> optionValueRepository)
        {
            _priceRepository = priceRepository;
            _productRepository = productRepository;
            _optionRepository = optionRepository;
            _optionValueRepository = optionValueRepository;
        }


        public async Task<IActionResult> Index(int? page, string sort, string? searchString, int? pageSize)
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
                                      PriceOption = _optionRepository.TableNoTracking.FirstOrDefault(y => y.Id == x.PriceOption).Name,
                                      SaleCount = x.Prices.Select(x => x.SaleCount).Sum()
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

        public IActionResult Detail(int productId)
        {
            ViewBag.ProductId = productId;
            ViewBag.ProductName = _productRepository.TableNoTracking.FirstOrDefault(x => x.Id == productId).PersianName;

            var model = _priceRepository.TableNoTracking
                                        .Where(t => t.ProductId == productId &&
                                                    t.IsDeleted == false)
                                        .Select(x => new GetAllPrice()
                                        {
                                            PurchasePrice = x.PurchasePrice,
                                            SaleCount = x.SaleCount,
                                            SalesPrice = x.SalesPrice,
                                            CreateDate = x.CreateDate,
                                            DeleteTime = x.DeleteTime,
                                            IsDeleted = x.IsDeleted,
                                            InitialInventory = x.InitialInventory,
                                            OptionValueName = x.OptionValue.Value
                                        });


            return View(model);

        }

        public async Task<IActionResult> Create(int id)
        {
            ViewBag.ProductId = id;
            ViewBag.OptionValue = _optionValueRepository.TableNoTracking
                                              .Where(t => t.IsDeleted == false)
                                              .Select(x => new GetAllOptionValue()
                                              {
                                                  Id = x.Id,
                                                  Name = x.Value
                                              });
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Create create, CancellationToken cancellationToken)
        {
            if (create is null)
            {
                return NotFound();
            }

            var lastPrice= _priceRepository.TableNoTracking.FirstOrDefault(x=>x.ProductId == create.ProductId &&
                                                                              x.IsDeleted== false &&
                                                                              x.OptionValueId==create.OptionValueId);
            if (lastPrice != null) {
                lastPrice.IsDeleted = true;
                lastPrice.DeleteTime = DateTime.UtcNow;
                await _priceRepository.UpdateAsync(lastPrice, cancellationToken);
            }
           

            var currentPrice = new Price
            {
                PurchasePrice = create.PurchasePrice,
                SaleCount= 0,
                CreateDate = DateTime.UtcNow,
                SalesPrice = create.SalesPrice,
                InitialInventory = create.InitialInventory,
                OptionValueId = create.OptionValueId,
                ProductId = create.ProductId,
                IsDeleted = false
            };
            await _priceRepository.AddAsync(currentPrice, cancellationToken);

            return RedirectToAction(nameof(Detail), new { productId = create.ProductId });

        }


    }
}