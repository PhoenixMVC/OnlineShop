using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Phoenix.Common.Utilities;
using Phoenix.Data.Repositories;
using Phoenix.Entities;
using Phoenix.ViewModels.AdminPanel.Discount;
using X.PagedList;

namespace Phoenix.OnlineShop.Admin.Controllers
{
    [AllowAnonymous]
    [Area("Admin")]
    public class DiscountController : Controller
    {
        private readonly IRepository<Price> _priceRepository;
        private readonly IRepository<PriceDiscount> _priceDiscountRepository;
        private readonly IRepository<Product> _productRepository;
        private readonly IRepository<Discount> _discountRepository;
        private readonly IRepository<Option> _optionRepository;
        public DiscountController(IRepository<Price> priceRepository,
            IRepository<PriceDiscount> priceDiscountRepository,
                               IRepository<Product> productRepository,
                               IRepository<Discount> discountRepository,
                               IRepository<Option> optionRepository)
        {
            _priceRepository = priceRepository;
            _priceDiscountRepository = priceDiscountRepository;
            _productRepository = productRepository;
            _discountRepository = discountRepository;
            _optionRepository = optionRepository;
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
                                        .Select(x => new GetAllDiscountAndPrice()
                                        {
                                            Id = x.Id,
                                            PurchasePrice = x.PurchasePrice,
                                            SaleCount = x.SaleCount,
                                            SalesPrice = x.SalesPrice,
                                            InitialInventory = x.InitialInventory,
                                            OptionValueName = x.OptionValue.Value,
                                            DiscountName = x.PriceDiscounts.FirstOrDefault(t => t.IsDeleted == false).Discount.Title,
                                            DiscountPercent = x.PriceDiscounts.FirstOrDefault(t => t.IsDeleted == false).Discount.Value.ToString(),
                                            StartDate = x.PriceDiscounts.FirstOrDefault(t => t.IsDeleted == false).Discount.StartDate,
                                            EndDate = x.PriceDiscounts.FirstOrDefault(t => t.IsDeleted == false).Discount.EndDate
                                        });


            return View(model);

        }

        public async Task<IActionResult> Create(int id)
        {
            ViewBag.ProductId = id;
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

            var discount = new Discount
            {
                EndDate = create.EndDate,
                StartDate = create.StartDate,
                Title = create.Title,
                Value = create.Value,
                IsDeleted = false
            };
            await _discountRepository.AddAsync(discount, cancellationToken);

            return RedirectToAction(nameof(Detail), new { productId = create.ProductId });

        }

        public async Task<IActionResult> Edit(int id)
        {
            ViewBag.PriceId = id;
            ViewBag.Discount = _discountRepository.TableNoTracking
                                             .Where(t => t.IsDeleted == false)
                                             .Select(x => new GetAllDiscount()
                                             {
                                                 Id = x.Id,
                                                 Name = x.Title + " " + x.Value.ToString()
                                             });
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Edit edit, CancellationToken cancellationToken)
        {
            if (edit is null)
            {
                return NotFound();
            }


            var priceDisount = _priceDiscountRepository.TableNoTracking.FirstOrDefault(t => t.PriceId == edit.PriceId &&
                                                                         t.IsDeleted == false);
            var productId = 0;

            if (priceDisount != null)
            {
                productId = priceDisount.Price.ProductId;
                priceDisount.IsDeleted = true;
                await _priceDiscountRepository.AddAsync(priceDisount, cancellationToken);
            }
            else
            {
                productId = _priceRepository.TableNoTracking.FirstOrDefault(t => t.Id == edit.PriceId).ProductId;
            }


            var priceDiscount = new PriceDiscount
            {
                PriceId = edit.PriceId,
                DiscountId = edit.DiscountId,
                IsDeleted = false
            };
            await _priceDiscountRepository.AddAsync(priceDiscount, cancellationToken);

            return RedirectToAction(nameof(Detail), new { productId = productId });

        }

    }
}