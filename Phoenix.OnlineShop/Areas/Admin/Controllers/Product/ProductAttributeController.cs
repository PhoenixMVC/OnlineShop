using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Phoenix.Data.Repositories;
using Phoenix.Entities;
using Phoenix.ViewModels.AdminPanel.ProductAttribute;
using System.Linq.Dynamic.Core;
using System.Text.Json;
using X.PagedList;

namespace Phoenix.OnlineShop.Admin.Controllers
{
    [AllowAnonymous]
    [Area("Admin")]
    public class ProductAttributeController : Controller
    {
        private readonly IRepository<Entities.Attribute> _attributeRepository;
       private readonly IRepository<ProductAttribute> _productAttributeRepository;

        public ProductAttributeController(IRepository<Entities.Attribute> attributeRepository,
                                           IRepository<ProductAttribute> productAttributeRepository
                                            )
        {
            _attributeRepository = attributeRepository;
            _productAttributeRepository = productAttributeRepository;
        }


        #region CRUD
        public IActionResult Index(int productId)
        {
            ViewBag.ProductId = productId;

            var model = _productAttributeRepository.TableNoTracking
                                        .Where(t=> t.ProductId == productId
                                                   && t.IsDeleted==false)
                                        .Select(x => new GetAllProductAttribute()
                                        {
                                            Id = x.ProductId,
                                           AttributeName = x.Attribute.PropertyName,
                                           ProductName=x.Product.PersianName,
                                           Value = x.Value
                                        });

            int i = 1;
            var tempModel = model.ToList();
            foreach (var item in tempModel)
            {
                item.RowNumber = i++;
            }
            return View(tempModel);

        }

        public async Task<IActionResult> Create(int id)
        {
            ViewBag.ProductId = id;
            ViewBag.Attribute = _attributeRepository.TableNoTracking
                                    .Where(t => t.IsDeleted == false)
                                    .Select(x => new GetAllAttribute()
                                    {
                                        Id = x.Id,
                                        Name=x.PropertyName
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

          
            var productAttribute = new ProductAttribute
            {
                ProductId = create.ProductId,
                AttributeId = create.AttributeId,
                Value = create.Value,   
                IsDeleted=false
            };
            await _productAttributeRepository.AddAsync(productAttribute, cancellationToken);

            return RedirectToAction(nameof(Index), new { productId = create.ProductId });

        }

        [HttpGet]
        public async Task<IActionResult> Edit(int productId,int attributeId, CancellationToken cancellationToken)
        {

            var model = await _productAttributeRepository.TableNoTracking
                                                         .FirstOrDefaultAsync(t => t.ProductId == productId &&
                                                                                   t.AttributeId == attributeId &&
                                                                                   t.IsDeleted == false);

            var edit = new Edit()
            {
                Value = model.Value,
                ProductId = model.ProductId,
                AttributeId = model.AttributeId,
            };

            return View(edit);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(Edit edit, CancellationToken cancellationToken)
        {
            var model = await _productAttributeRepository.TableNoTracking
                                  .FirstAsync(t => t.ProductId == edit.ProductId &&
                                                   t.AttributeId == edit.AttributeId &&
                                                   t.IsDeleted == false);

            model.Value = edit.Value;

            await _productAttributeRepository.UpdateAsync(model, cancellationToken);

            return RedirectToAction(nameof(Index), new { productId = model.ProductId });
        }

        public async Task<IActionResult> Delete(long? id)
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int productId, int attributeId, CancellationToken cancellationToken)
        {
            var model = await _productAttributeRepository.TableNoTracking
                                                         .FirstOrDefaultAsync(t => t.ProductId == productId &&
                                                                                   t.AttributeId == attributeId &&
                                                                                   t.IsDeleted == false,HttpContext.RequestAborted);
            if (model != null)
            {
                model.IsDeleted = true;
                await _productAttributeRepository.UpdateAsync(model, cancellationToken);

            }
            return RedirectToAction(nameof(Index), new { productId = model.ProductId });
        }


        #endregion

    }
}