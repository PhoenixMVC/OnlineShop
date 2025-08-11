using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Phoenix.Data.Repositories;
using Phoenix.Entities;
using Phoenix.ViewModels.AdminPanel.AllRoute;

namespace Phoenix.GeneNHealth.Admin.Controllers
{
    [AllowAnonymous]
    [Area("Admin")]
    public class AllRouteController : Controller
    {

        private readonly IRepository<AllRoute> _repository;
        public AllRouteController(IRepository<AllRoute> repository)
        {
            _repository = repository;
        }

        public async Task<IActionResult> Index()
        {
            int i = 1;
            var model = await _repository.TableNoTracking
                                         .Select(x => new GetAllRoute()
                  {
                      Id = x.Id,
                      Path = x.Path,
                      ShowAdminDescription = x.ShowAdminDescription,
                      ShowAdmin = x.ShowAdmin,
                  })
                                         .ToListAsync(HttpContext.RequestAborted);
            foreach (var item in model)
            {
                item.RowNumber = i++;
            }
            return View(model);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var editRoute = _repository.GetById(id);
            var model = new EditRoute()
            {
                Id = id,
                ShowAdmin = editRoute.ShowAdmin,
                ShowAdminDescription = editRoute.ShowAdminDescription,
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditRoute editRoute, CancellationToken cancellationToken)
        {
            if (editRoute is null)
            {
                return NotFound();
            }
            var model = _repository.GetById(editRoute.Id);
            model.ShowAdmin = editRoute.ShowAdmin;
            model.ShowAdminDescription = editRoute.ShowAdminDescription;

            await _repository.UpdateAsync(model, cancellationToken);
            return RedirectToAction(nameof(Index));

        }
  
    

    }
}