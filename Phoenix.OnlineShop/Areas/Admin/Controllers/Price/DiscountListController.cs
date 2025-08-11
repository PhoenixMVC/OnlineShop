using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Phoenix.Common.Utilities;
using Phoenix.Data.Repositories;
using Phoenix.Entities;
using Phoenix.ViewModels.AdminPanel.DiscountList;
using X.PagedList;
using Phoenix.Common;

namespace Phoenix.OnlineShop.Admin.Controllers
{
    [AllowAnonymous]
    [Area("Admin")]
    public class DiscountListController : Controller
    {

        private readonly IRepository<Discount> _discountRepository;
        public DiscountListController(IRepository<Discount> discountRepository)
        {
            _discountRepository = discountRepository;
        }


        public async Task<IActionResult> Index(int? page, string sort, string? searchString, int? pageSize)
        {
            var pageIndex = (page ?? 1) - 1;
            var recordsPerPage = pageSize ?? 10;
            bool ascending = true;

            ViewData["pageSize"] = recordsPerPage;

            var model = _discountRepository.TableNoTracking
                                           .Select(x => new GetAllDiscount()
                                           {
                                               Id = x.Id,
                                               Title = x.Title,
                                               EndDateToShamsi = x.EndDate.ToShamsi(),
                                               StartDateToShamsi = x.StartDate.ToShamsi(),
                                               IsDeleted = x.IsDeleted,
                                               Value = x.Value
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

            model = tempModel.AsQueryable();
            model = model
                     .Skip(pageIndex * recordsPerPage)
                     .Take(recordsPerPage);

            var modelPagedList = new StaticPagedList<GetAllDiscount>(model, pageIndex + 1, recordsPerPage, totalPostCount);
            return View(modelPagedList);

        }


        public async Task<IActionResult> Create()
        {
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
                EndDate = create.EndDate?.StringToDateTime(),
                StartDate = create.StartDate?.StringToDateTime(),
                Title = create.Title,
                Value = create.Value,
                IsDeleted = false
            };
            await _discountRepository.AddAsync(discount, cancellationToken);

            return RedirectToAction(nameof(Index));

        }


        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            var model = await _discountRepository.GetByIdAsync(cancellationToken, id);

            if (model != null)
            {

                var edit = new Edit()
                {
                    Id = model.Id,
                    Title = model.Title,
                    StartDate = model.StartDate?.ToString("yyyy-MM-dd") ?? "",
                    EndDate = model.EndDate?.ToString("yyyy-MM-dd") ?? "",

                    Value = model.Value,
                };

                return View(edit);
            }

            else
            {
                return NotFound();
            }

        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Edit edit, CancellationToken cancellationToken)
        {

            var model = await _discountRepository.GetByIdAsync(cancellationToken, id);
            if (model == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                model.Title = edit.Title;
                model.Value = edit.Value;
                model.StartDate = edit.StartDate?.StringToDateTime();
                model.EndDate = edit.EndDate?.StringToDateTime();

                await _discountRepository.UpdateAsync(model, cancellationToken);

                return RedirectToAction(nameof(Index));
            }

            return View(edit);

        }

        public async Task<IActionResult> Delete(int? id)
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var model = await _discountRepository.TableNoTracking
                                       .FirstOrDefaultAsync(x => x.Id == id, HttpContext.RequestAborted);
            if (model != null)
            {
                model.IsDeleted = true;
                await _discountRepository.UpdateAsync(model, cancellationToken);

            }
            return RedirectToAction(nameof(Index));
        }



    }
}