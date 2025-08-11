using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Phoenix.Common.Utilities;
using Phoenix.Data.Repositories;
using Phoenix.Entities;
using Phoenix.ViewModels.AdminPanel.Product;
using System.Linq.Dynamic.Core;
using X.PagedList;

namespace Phoenix.OnlineShop.Admin.Controllers
{
    [AllowAnonymous]
    [Area("Admin")]
    public class ProductController : Controller
    {
        private readonly IRepository<Product> _productRepository;
        private readonly IRepository<ProductMedia> _productImageRepository;
        private readonly IRepository<Category> _categoryRepository;
        private readonly IRepository<Warranty> _warrantyRepository;
        private readonly IRepository<Brand> _brandRepository;
        private readonly IRepository<Option> _optionRepository;

        public ProductController(IRepository<Product> productRepository,
                                            IRepository<ProductMedia> productImageRepository,
                                            IRepository<Category> categoryRepository,
                                            IRepository<Warranty> warrantyRepository,
                                            IRepository<Brand> brandRepository,
                                            IRepository<Option> optionRepository)
        {
            _productRepository = productRepository;
            _productImageRepository = productImageRepository;
            _categoryRepository = categoryRepository;
            _warrantyRepository = warrantyRepository;
            _brandRepository = brandRepository;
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
                                      CategoryName = x.Category.Name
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

        public async Task<IActionResult> Create()
        {
            ViewBag.Category = _categoryRepository.TableNoTracking
                                    .Where(t => t.IsDeleted == false)
                                    .Select(x => new GetAllCategory()
                                    {
                                        Id = x.Id,
                                        Name = x.Name,
                                    });

            ViewBag.Brand = _brandRepository.TableNoTracking
                                    .Where(t => t.IsDeleted == false)
                                    .Select(x => new GetAllBrand()
                                    {
                                        Id = x.Id,
                                        Name = x.PersianName,
                                    });

            ViewBag.Warranty = _warrantyRepository.TableNoTracking
                                    .Where(t => t.IsDeleted == false)
                                    .Select(x => new GetAllWarranty()
                                    {
                                        Id = x.Id,
                                        Name = x.Name,
                                    });

            ViewBag.PriceOption = _optionRepository.TableNoTracking
                                    .Where(t => t.IsDeleted == false)
                                    .Select(x => new GetAllOption()
                                    {
                                        Id = x.Id,
                                        Name = x.Name,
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

            var product = new Product
            {
                PersianName = create.PersianName,
                EnglishName = create.EnglishName,
                Description = create.Description,
                MetaDescription = create.MetaDescription,
                MetaKeywords = create.MetaKeywords,
                MetaTitle = create.MetaTitle,
                SeoName = create.SeoName,
                LastVisitCount = create.LastVisitCount,
                Model = create.Model,
                BrandId = create.BrandId,
                WarrantyId = create.WarrantyId,
                CategoryId = create.CategoryId,
                IsDeleted = false,
                IsExist = create.Enable,
                Code = create.Code,
                Sort = create.Sort,
                Weight = create.Weight,
                CreateDate = DateTime.Now

            };
            await _productRepository.AddAsync(product, cancellationToken);

            return RedirectToAction(nameof(Index));

        }

        public async Task<IActionResult> Edit(long id, string controllerName, string actionName)
        {
            ViewBag.Category = _categoryRepository.TableNoTracking
                               .Where(t => t.IsDeleted == false)
                               .Select(x => new GetAllCategory()
                               {
                                   Id = x.Id,
                                   Name = x.Name,
                               });

            ViewBag.Brand = _brandRepository.TableNoTracking
                                    .Where(t => t.IsDeleted == false)
                                    .Select(x => new GetAllBrand()
                                    {
                                        Id = x.Id,
                                        Name = x.PersianName,
                                    });

            ViewBag.Warranty = _warrantyRepository.TableNoTracking
                                    .Where(t => t.IsDeleted == false)
                                    .Select(x => new GetAllWarranty()
                                    {
                                        Id = x.Id,
                                        Name = x.Name,
                                    });

            ViewBag.PriceOption = _optionRepository.TableNoTracking
                                  .Where(t => t.IsDeleted == false)
                                  .Select(x => new GetAllOption()
                                  {
                                      Id = x.Id,
                                      Name = x.Name,
                                  });

            var product = await _productRepository.TableNoTracking.FirstAsync(t => t.Id == id);

            var edit = new Edit()
            {
                Id = product.Id,
                Description = product.Description,
                CategoryId = product.CategoryId,
                BrandId = product.BrandId,
                WarrantyId = product.WarrantyId,
                Weight = product.Weight,
                Model = product.Model,
                BarCode = product.BarCode,
                Code = product.Code,
                LastVisitCount = product.LastVisitCount,
                IsExist = product.IsExist,
                EnglishName = product.EnglishName,
                PersianName = product.PersianName,
                MetaDescription = product.MetaDescription,
                MetaKeywords = product.MetaKeywords,
                MetaTitle = product.MetaTitle,
                SeoName = product.SeoName,
                Sort = product.Sort,
                PriceOption=product.PriceOption

            };
            return View(edit);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Edit edit, CancellationToken cancellationToken)
        {
            var product = await _productRepository.TableNoTracking.FirstAsync(t => t.Id == edit.Id);

            product.Description = edit.Description;
            product.PersianName = edit.PersianName;
            product.EnglishName = edit.EnglishName;
            product.UpdateDate = DateTime.Now;
            product.CategoryId = edit.CategoryId;
            product.BarCode = edit.BarCode;
            product.Code = edit.Code;
            product.BrandId = edit.BrandId;
            product.WarrantyId = edit.WarrantyId;
            product.IsExist = edit.IsExist;
            product.MetaTitle = edit.MetaTitle;
            product.MetaDescription = edit.MetaDescription;
            product.MetaKeywords = edit.MetaKeywords;
            product.LastVisitCount = edit.LastVisitCount;
            product.Model = edit.Model;
            product.SeoName = edit.SeoName;
            product.Sort = edit.Sort;
            product.Weight = edit.Weight;
            product.PriceOption = edit.PriceOption;

            await _productRepository.UpdateAsync(product, cancellationToken);

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var model = await _productRepository.TableNoTracking
                                       .FirstOrDefaultAsync(x => x.Id == id, HttpContext.RequestAborted);
            if (model != null)
            {
                model.IsDeleted = true;
                await _productRepository.UpdateAsync(model, cancellationToken);

            }
            return RedirectToAction(nameof(Index));
        }

    }
}