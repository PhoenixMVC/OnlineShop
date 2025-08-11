using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Phoenix.Common.Utilities;
using Phoenix.Data.Repositories;
using Phoenix.Entities;
using Phoenix.ViewModels.AdminPanel.Attribute;
using System.Linq.Dynamic.Core;
using X.PagedList;


namespace Phoenix.OnlineShop.Admin.Controllers
{
    [AllowAnonymous]
    [Area("Admin")]
    public class AttributeController : Controller
    {
        private readonly IRepository<Entities.Attribute> _repository;
        private IWebHostEnvironment _hostingEnvironment;
        public AttributeController(IRepository<Entities.Attribute> repository, IWebHostEnvironment hostingEnvironment)
        {
            _repository = repository;
            _hostingEnvironment = hostingEnvironment;
        }
        public IActionResult Index(int? page, string sort, string searchString, int? pageSize)
        {
            var pageIndex = (page ?? 1) - 1;
            var recordsPerPage = pageSize ?? 10;
            bool ascending = true;
            ViewData["pageSize"] = recordsPerPage;
            int i = 1;
            var searchResult = false;
            if (searchString == null)
                searchResult = true;
            var model = _repository.TableNoTracking
                                  .Where(t => (t.PropertyName.Contains(searchString) ||
                                              searchResult) &&
                                              t.IsDeleted == false)
                                   .Select(x => new GetAllAttribute()
                                   {
                                       Id = x.Id,
                                       PropertyName = x.PropertyName,
                                       PropertyDescription = x.PropertyDescription,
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
            var tempModel = model.ToList();
            foreach (var item in tempModel)
            {
                item.RowNumber = i++;
            }
            model = tempModel.AsQueryable();
            model = model
                     .Skip(pageIndex * recordsPerPage)
                     .Take(recordsPerPage);

            var modelPagedList = new StaticPagedList<GetAllAttribute>(model, pageIndex + 1, recordsPerPage, totalPostCount);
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

            if (ModelState.IsValid)
            {
                var model = new Entities.Attribute()
                {
                    PropertyName = create.PropertyName,
                    PropertyDescription = create.PropertyDescription,
                    IsDeleted = false,
                    CreateDate = DateTime.Now
                };

                await _repository.AddAsync(model, cancellationToken);

                TempData["Message"] = "مشخصه جدید با موفقیت ثبت شد";
                TempData["Style"] = "alert alert-success";

                return RedirectToAction(nameof(Index));

            }

            return RedirectToAction("Create");

        }

        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            var model = await _repository.GetByIdAsync(cancellationToken, id);

            if (model != null)
            {

                var edit = new Edit()
                {
                    Id = model.Id,
                    PropertyName = model.PropertyName,
                    PropertyDescription = model.PropertyDescription,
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

            var model = await _repository.GetByIdAsync(cancellationToken, id);
            if (model == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
              
                model.PropertyName = edit.PropertyName;
                model.PropertyDescription = edit.PropertyDescription;
                model.UpdateDate = DateTime.Now;

                await _repository.UpdateAsync(model, cancellationToken);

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
            var model = await _repository.TableNoTracking
                                       .FirstOrDefaultAsync(x => x.Id == id, HttpContext.RequestAborted);
            if (model != null)
            {
                model.IsDeleted = true;
                await _repository.UpdateAsync(model, cancellationToken);

            }
            return RedirectToAction(nameof(Index));
        }
    }
}