using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Phoenix.Common.Utilities;
using Phoenix.Data.Repositories;
using Phoenix.Entities;
using Phoenix.ViewModels.WebSite.Product;
using System.Data;
using System.Security.Claims;
using System.Text;
using X.PagedList;

namespace Phoenix.OnlineShop.Controllers
{
    [AllowAnonymous]
    public class ProductController : Controller
    {

        private readonly IRepository<Product> _productRepository;
        private readonly IRepository<Brand> _brandRepository;
        private readonly IRepository<PriceDiscount> _priceDiscountRepository;
        public ProductController(IRepository<Product> productRepository, IRepository<Brand> brandRepository,
            IRepository<PriceDiscount> priceDiscountRepository)
        {
            _productRepository = productRepository;
            _brandRepository = brandRepository;
            _priceDiscountRepository = priceDiscountRepository;
        }

        public async Task<IActionResult> Index(int? id, string brandIds, string priceRange, string isOff,
                                               string isExist, int? page, int sortOrder = 0)
        {
            if (!id.HasValue)
                return NotFound();

            var dateNow = DateTime.Now;
            var pageIndex = (page ?? 1) - 1;
            var pageSize = 6;
            ViewData["pageIndex"] = pageIndex;
            ViewBag.Id = id;

            //  کویری اصلی با فیلترهای اولیه
            var query = _productRepository.TableNoTracking
                                           .Where(x => !x.IsDeleted && x.CategoryId == id);


            if (!query.Any())
            {
                var emptyPagedList = new StaticPagedList<ProductList>(
                    Enumerable.Empty<ProductList>(), pageIndex + 1, pageSize, 0);

                return View(emptyPagedList);
            }
            // فیلتر برند
            if (!string.IsNullOrEmpty(brandIds))
            {
                var brandIdList = brandIds.Split(",", StringSplitOptions.RemoveEmptyEntries)
                                          .Select(int.Parse)
                                          .ToList();
                query = query.Where(x => brandIdList.Contains(x.BrandId));
                ViewBag.BrandChecked = brandIds;
            }
            else
            {
                ViewBag.BrandChecked = null;
            }

            // فیلتر فقط کالاهای موجود
            if (isExist == "true")
            {
                query = query.Where(x => x.Prices.Where(p => !p.IsDeleted).Sum(p => p.InitialInventory) > 0);
            }

            // فیلتر تخفیف‌دار
            if (isOff == "true")
            {
                query = query.Where(x =>
                    x.Prices
                        .Where(p => !p.IsDeleted)
                        .OrderByDescending(p => p.SalesPrice)
                        .Select(p => p.PriceDiscounts
                            .Any(d => !d.IsDeleted && d.Discount != null && d.Discount.Value > 0))
                        .FirstOrDefault() == true
                );
            }

            var model = query.Select(x => new ProductList
            {
                Id = x.Id,
                Name = x.PersianName,
                Code = x.Code,
                Sort = x.Sort,
                CreateDate = x.CreateDate,
                Category = x.Category.Name,
                ParentCategoryId = x.Category.ParentCategoryId,
                LastVisitCount = x.LastVisitCount,
                IsExist = x.Prices.Where(p => !p.IsDeleted).Sum(p => p.InitialInventory) > 0,
                BrandName = x.Brand.EnglishName,
                BrandId = x.BrandId,
                ImageName = x.ProductMedias
            .Where(p => p.IsImage)
            .OrderByDescending(p => p.IsDefault)
            .Select(p => p.MediaName)
            .FirstOrDefault(),

                // پیدا کردن قیمت اصلی کمترین قیمت نهایی (برای نمایش بدون تخفیف)
                SalePrice = x.Prices
            .Where(p => !p.IsDeleted)
            .Select(p => new
            {
                SalePrice = p.SalesPrice,
                Discount = p.PriceDiscounts
                    .Where(d => !d.IsDeleted && d.Discount != null &&
                                d.Discount.StartDate <= dateNow && d.Discount.EndDate >= dateNow)
                    .Select(d => (int?)d.Discount.Value)
                    .FirstOrDefault() ?? 0
            })
            .OrderBy(p => ((100 - p.Discount) * p.SalePrice) / 100)
            .Select(p => p.SalePrice)
            .FirstOrDefault(),

                // درصد تخفیف قیمت انتخاب‌شده
                DiscountValue = x.Prices
            .Where(p => !p.IsDeleted)
            .Select(p => new
            {
                Discount = p.PriceDiscounts
                    .Where(d => !d.IsDeleted && d.Discount != null &&
                                d.Discount.StartDate <= dateNow && d.Discount.EndDate >= dateNow)
                    .Select(d => (int?)d.Discount.Value)
                    .FirstOrDefault() ?? 0,

                FinalPrice = ((100 - (
                    p.PriceDiscounts
                        .Where(d => !d.IsDeleted && d.Discount != null &&
                                    d.Discount.StartDate <= dateNow && d.Discount.EndDate >= dateNow)
                        .Select(d => (int?)d.Discount.Value)
                        .FirstOrDefault() ?? 0)) * p.SalesPrice) / 100
            })
            .OrderBy(p => p.FinalPrice)
            .Select(p => p.Discount)
            .FirstOrDefault(),

                // عنوان تخفیف قیمت انتخاب‌شده
                DiscountTitle = x.Prices
            .Where(p => !p.IsDeleted)
            .Select(p => new
            {
                Title = p.PriceDiscounts
                    .Where(d => !d.IsDeleted && d.Discount != null &&
                                d.Discount.StartDate <= dateNow && d.Discount.EndDate >= dateNow)
                    .Select(d => d.Discount.Title)
                    .FirstOrDefault() ?? "",

                FinalPrice = ((100 - (
                    p.PriceDiscounts
                        .Where(d => !d.IsDeleted && d.Discount != null &&
                                    d.Discount.StartDate <= dateNow && d.Discount.EndDate >= dateNow)
                        .Select(d => (int?)d.Discount.Value)
                        .FirstOrDefault() ?? 0)) * p.SalesPrice) / 100
            })
            .OrderBy(p => p.FinalPrice)
            .Select(p => p.Title)
            .FirstOrDefault()
            });

            //فیلتر قیمت
            if (!string.IsNullOrEmpty(priceRange))
            {
                model = model.Where(m => m.SalePrice <= priceRange.ToInt());
            }

            // محاسبه تعداد کل آیتم‌ها
            var totalPostCount = await model.CountAsync();

            // صفحه‌بندی
            var pagedItems = await model.Skip(pageIndex * pageSize)
                                        .Take(pageSize)
                                        .ToListAsync();
            switch (sortOrder)
            {
                case 1:
                    model = model.OrderBy(p => p.SalePrice);
                    break;
                case 2:
                    model = model.OrderByDescending(p => p.CreateDate);
                    break;
                case 3:
                    model = model.OrderByDescending(p => p.LastVisitCount);
                    break;
                default:
                    model = model.OrderBy(p => p.Id); // یا هر ترتیب پیش‌فرضی که مدنظرت هست
                    break;
            }
            var products = new StaticPagedList<ProductList>(pagedItems, pageIndex + 1, pageSize, totalPostCount);

            // دریافت برندها برای نمایش فیلترها
            ViewBag.Brands = await _brandRepository.TableNoTracking
                                                   .Where(t => !t.IsDeleted)
                                                   .Select(x => new BrandList
                                                   {
                                                       Id = x.Id,
                                                       PersianName = x.PersianName,
                                                       EnglishName = x.EnglishName
                                                   }).ToListAsync();

            return View(products);
        }

        public async Task<IActionResult> Detail(int? id, CancellationToken cancellationToken)
        {
            if (!id.HasValue)
            {
                return NotFound();
            }

                  var productDetail = _productRepository.Table
                                                  .Include(p => p.Category)
                                                  .Include(p => p.Brand)
                                                  .Include(p => p.ProductMedias)
                                                  .Include(p => p.ProductComments)
                                                  .ThenInclude(pc => pc.User)
                                                  .Include(p => p.Prices)
                                                  .ThenInclude(ov => ov.OptionValue)
                                                       .ThenInclude(o => o.Option)
                                                  .Include(p => p.ProductAttributes)
                                                       .ThenInclude(a => a.Attribute)
                                                  .FirstOrDefault(p => p.Id == id && !p.IsDeleted);


            if (productDetail == null)
            {
                return NotFound();
            }

            productDetail.LastVisitCount = productDetail.LastVisitCount + 1;
            await _productRepository.UpdateAsync(productDetail, cancellationToken);

            List<ProductImageList> lstImage = new List<ProductImageList>();
            foreach (var item in productDetail.ProductMedias)
            {
                lstImage.Add(new ProductImageList
                {
                    Id = item.Id,
                    ImageName = item.MediaName,
                    IsDefault = item.IsDefault
                });
            }

            List<ProductAttributeList> lstAttribute = new List<ProductAttributeList>();
            foreach (var item in productDetail.ProductAttributes)
            {
                lstAttribute.Add(new ProductAttributeList
                {
                    AttributeId = item.Attribute.Id,
                    AttributeName = item.Attribute.PropertyName,
                    AttributeValue = item.Value
                });
            }

            var priceIds = productDetail.Prices.Where(p => !p.IsDeleted).Select(p => p.Id).ToList();

            var dateNow = DateTime.Now;
            var discounts = await _priceDiscountRepository.TableNoTracking
                                                          .Where(pd => priceIds.Contains(pd.PriceId)
                                                                         && pd.Discount.StartDate <= dateNow
                                                                         && pd.Discount.EndDate >= dateNow
                                                                         && !pd.Discount.IsDeleted)
                                                          .Select(pd => new
                                                            {
                                                                pd.PriceId,
                                                                DiscountValue = pd.Discount.Value
                                                            }).ToListAsync();


            List<OptionPriceList> lstOption = new List<OptionPriceList>();

            // استفاده از StringBuilder برای ساخت pricelist در قالب JS-friendly
           var pricelistBuilder = new StringBuilder("{");

            // فقط Price های معتبر که حذف نشده‌اند
            var prices = productDetail.Prices
                .Where(p => !p.IsDeleted)
                .OrderBy(p => p.SalesPrice)
                .ToList(); // فیلتر کردن و مرتب‌سازی قبل از استفاده

            foreach (var item in prices)
            {

                var discountValue = discounts.FirstOrDefault(d => d.PriceId == item.Id)?.DiscountValue ?? 0;

                // محاسبه قیمت تخفیف‌خورده
                int salePrice = item.SalesPrice;
                int finalPrice = ((100 - discountValue) * salePrice) / 100;

                // افزودن به لیست OptionPriceList
                lstOption.Add(new OptionPriceList
                {
                    Id = item.OptionValueId,
                    Name = item.OptionValue?.Value ?? "-",
                    OptionName = item.OptionValue?.Option?.Name ?? "-",
                    SalePrice = salePrice,
                    FinalPrice = finalPrice,
                    DiscountValue = discountValue
                });

                // ساخت رشته برای ارسال به جاوااسکریپت
                pricelistBuilder.AppendFormat("i_{0}:{{ saleprice:'{1} تومان', finalprice:'{2} تومان', discountvalue:'{3}%' }},",
                                               item.OptionValueId,
                                               salePrice.ToString("N0"),
                                               finalPrice.ToString("N0"),
                                               discountValue);
            }

            // حذف آخرین کاما اضافی
            if (lstOption.Any())
                pricelistBuilder.Length--;

            pricelistBuilder.Append("}");
            string pricelist = pricelistBuilder.ToString();


            var UserId = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            int userid = 0;
            if (UserId != null)
            {
                userid = Convert.ToInt32(UserId);
            }
            List<ProductCommentList> lstComment = new List<ProductCommentList>();
            //foreach (var item in productDetail.ProductComments.Where(pc => pc.Approved == true))
            //{
            //    lstComment.Add(new ProductCommentList
            //    {
            //        Id = item.Id,
            //        SendDate = item.SendDate.ToPersianDayMonthYearString(),
            //        RoleComment = item.RoleComment,
            //        Title = item.Title,
            //        Text = item.Text,
            //        UserName = item.User.FirstName + " " + item.User.LastName,
            //        IsVoted = (item.LikeComments.Where(c => c.UserId == userid && c.CommentId == item.Id).Count() > 0) ? true : false,
            //        Likes = item.LikeComments.Where(c => c.CommentId == item.Id && c.Value == 1).Count(),
            //        DisLikes = item.LikeComments.Where(c => c.CommentId == item.Id && c.Value == 0).Count()
            //    });
            //}


            ProductDetail detailVM = new ProductDetail()
            {
                Id = productDetail.Id,
                Name = productDetail.PersianName,
                Code = productDetail.Code,
                Model = productDetail.Model,
                Description = productDetail.Description,
                CategoryId = productDetail.CategoryId,
                CategoryName = productDetail.Category.Name,
                BrandName = productDetail.Brand.PersianName,
                OptionPriceLists = lstOption,
                ProductAttributeLists = lstAttribute,
                ProductImageLists = lstImage.OrderByDescending(x => x.IsDefault).ToList(),
                DefaultImage = (lstImage.FirstOrDefault(x => x.IsDefault == true) == null) ?
                                lstImage[0].ImageName :
                                lstImage.FirstOrDefault(x => x.IsDefault == true).ImageName,
                PriceList = pricelist,
                // ProductCommentLists = lstComment,
                // IsFavorite = productDetail.UserFavorites.Where(u => u.UserId == userid).Count() > 0 ? true : false
            };

            return View(detailVM);

        }

    }
}