using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Phoenix.Data.Repositories;
using Phoenix.Entities;
using Phoenix.ViewModels.WebSite.HomePage;

namespace Phoenix.OnlineShop.Components
{
    public class CategoryViewComponent : ViewComponent
    {
        private readonly IRepository<Category> _repository;
        private readonly IMemoryCache _memoryCache;
        public CategoryViewComponent(IRepository<Category> repository, IMemoryCache memoryCache)
        {
            _repository = repository;
            _memoryCache = memoryCache;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var model = await _memoryCache.GetOrCreateAsync("Category", async entry =>
            {
               // entry.SlidingExpiration = TimeSpan.FromDays(90);
               // entry.SlidingExpiration = TimeSpan.FromSeconds(1);
                var qCategory = await _repository.TableNoTracking
                                              .Where(c => c.IsDeleted == false )
                                              .Select(x => new CategoryList()
                                              {
                                                  Id = x.Id,
                                                  Slug = x.Slug,
                                                  Name = x.Name,
                                                  ParentCategoryId = x.ParentCategoryId,
                                                  Sort = x.Sort,
                                                  ImageName=x.ImageName,
                                                  ItemLevel = x.ItemLevel
                                              })
                                              .ToListAsync(HttpContext.RequestAborted);
                return qCategory;
            });

            return await Task.FromResult((IViewComponentResult)View("Category", model));
        }
    }
}