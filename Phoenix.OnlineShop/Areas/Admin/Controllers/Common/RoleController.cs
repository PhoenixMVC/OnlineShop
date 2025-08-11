using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Phoenix.Common.Utilities;
using Phoenix.Data.Repositories;
using Phoenix.Entities;
using Phoenix.ViewModels.AdminPanel.AllRoute;
using Phoenix.ViewModels.AdminPanel.Role;
using System;
using System.Linq.Expressions;
using System.Text.Json;


namespace Phoenix.GeneNHealth.Admin.Controllers
{
    [AllowAnonymous]
    [Area("Admin")]
    public class RoleController : Controller
    {
        private readonly IRoleRepository _roleRepository;
        private readonly IRepository<AllRoute> _routeRepository;
        private readonly IRepository<RoleAuthorizedRoute> _roleAuthorizedRouteRepository;
        public RoleController(IRoleRepository roleRepository,
                              IRepository<AllRoute> routeRepository,
                              IRepository<RoleAuthorizedRoute> roleAuthorizedRouteRepository)
        {
            _roleRepository = roleRepository;
            _routeRepository = routeRepository;
            _roleAuthorizedRouteRepository = roleAuthorizedRouteRepository;
        }
        public async Task<IActionResult> Index()
        {
            var model = _roleRepository.GetALLRole();
         
           // IQueryable<GetRole> sortedPeople = model.OrderByField("Name", false);

            return View(model);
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

            var role = new Role
            {
                Name = create.Name,
                Description = create.Description
            };
            await _roleRepository.AddAsync(role, cancellationToken);

            return RedirectToAction(nameof(Index));

        }

        public async Task<IActionResult> EditRoute(int roleId)
        {
            var allRouteForAdmin = await _routeRepository
                                          .TableNoTracking
                                          .Where(r => r.ShowAdmin == true)
                                          .Select(x => new GetAllRouteForAdmin()
                                          {
                                              Id = x.Id,
                                              ShowAdminDescription = x.ShowAdminDescription
                                          })
                                         .ToListAsync(HttpContext.RequestAborted);

            var roleAuthorizeRoutes = _roleAuthorizedRouteRepository
                .TableNoTracking
                .Where(r => r.RoleId == roleId)
                .ToList();

            foreach (var item in allRouteForAdmin)
            {
                if (roleAuthorizeRoutes.Any(r => r.RouteId == item.Id))
                {
                    item.IsAthorized = true;
                }
            }

            ViewBag.RoleId=roleId;

            return View(allRouteForAdmin);
        }

        [HttpPost]
        public async Task<IActionResult> EditRoute([FromBody] Object datas)
        {

            var results = JsonSerializer.Deserialize<ListEditRoutRole>(datas.ToString());
            var routeIds = results.items;
            var roleId = results.roleId.ToInt();

            var roleAuthorizeRoutes = _roleAuthorizedRouteRepository
                .TableNoTracking
                .Where(r => r.RoleId == roleId)
                .ToList();

            _roleAuthorizedRouteRepository.DeleteRange(roleAuthorizeRoutes);

            
            var newRouteList = new List<RoleAuthorizedRoute>();
            foreach (var item in routeIds)
            {
                var newRoute = new RoleAuthorizedRoute();
                newRoute.RouteId=item.Id.ToInt();
                newRoute.RoleId=roleId;
                newRoute.Allow = true;
                newRouteList.Add(newRoute);
            }
            _roleAuthorizedRouteRepository.AddRange(newRouteList);

            return new JsonResult(new { id = "1", text = "ثبت دسترسی ها با موفقیت انجام شد" });

        }
    }
}