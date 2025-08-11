using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Phoenix.Common.Utilities;
using Phoenix.Data.Repositories;
using Phoenix.Entities;
using Phoenix.ViewModels.AdminPanel.City;
using System.Linq.Dynamic.Core;
using X.PagedList;

namespace Phoenix.OnlineShop.Admin.Controllers
{
    //[AllowAnonymous]
    //[Area("Admin")]
    //public class CityController : Controller
    //{
    //    private readonly IRepository<Province> _provinceRepository;
    //    private readonly IRepository<City> _cityRepository;
    //    public CityController(IRepository<Province> provinceRepository,
    //                                        IRepository<City> cityRepository)
    //    {
    //        _provinceRepository = provinceRepository;
    //        _cityRepository = cityRepository;
          

    //    }

    //    public async Task<IActionResult> Index(int? page, string sort, string? searchString, int? pageSize)
    //    {
    //        var pageIndex = (page ?? 1) - 1;
    //        var recordsPerPage = pageSize ?? 10;
    //        bool ascending = true;

    //        ViewData["pageSize"] = recordsPerPage;
    //        int i = 1;
    //        var searchResult = false;
    //        if (searchString == null)
    //            searchResult = true;
    //        var model = _cityRepository.TableNoTracking
    //                              .Where(t => t.Name.Contains(searchString)
    //                              || searchResult)
    //                              .Select(x => new GetAllCity()
    //                              {
    //                                  Id = x.Id,
    //                                 ProvinceName=x.Province.Name,
    //                                 Latitude=x.Latitude,
    //                                 Longitude=x.Longitude,
    //                                 Name=x.Name
    //                              });

    //        int totalPostCount = model.Count();

    //        ViewData["searchString"] = searchString;

    //        if (sort == null)
    //        {
    //            sort = "Id";
    //        }

    //        if (sort.EndsWith("_Desc") == true)
    //        {
    //            ascending = false;
    //            sort = sort.Substring(0, sort.Length - 5);
    //        }

    //        model = model.OrderByField(sort, ascending);
    //        var tempModel = await model.ToListAsync();
    //        foreach (var item in tempModel)
    //        {
    //            item.RowNumber = i++;
    //        }
    //        model = tempModel.AsQueryable();
    //        model = model
    //                 .Skip(pageIndex * recordsPerPage)
    //                 .Take(recordsPerPage);

    //        var modelPagedList = new StaticPagedList<GetAllCity>(model, pageIndex + 1, recordsPerPage, totalPostCount);
    //        return View(modelPagedList);

    //    }

    //    public async Task<IActionResult> Create()
    //    {
    //        ViewBag.Province = _provinceRepository.TableNoTracking
    //                                .Select(x => new GetAllProvince()
    //                                {
    //                                    Id = x.Id,
    //                                    Name = x.Name,
    //                                });

    //        return View();
    //    }


    //    [HttpPost]
    //    [ValidateAntiForgeryToken]
    //    public async Task<IActionResult> Create(Create create, CancellationToken cancellationToken)
    //    {
          
    //        if (ModelState.IsValid)
    //        {
              

    //            var city = new City()
    //            {
    //                Name = create.n,
    //                Description = create.Description,
    //                OptionId = create.OptionId,
    //                IsDeleted = false,
    //                CreateDate = DateTime.Now
    //            };

    //            await _optionValueRepository.AddAsync(optionValue, cancellationToken);

    //            TempData["Message"] = "پارامتر قیمتی جدید با موفقیت ثبت شد";
    //            TempData["Style"] = "alert alert-success";

    //            return RedirectToAction(nameof(Index));

    //        }

    //        return RedirectToAction("Create");

    //    }

    //    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    //    {
    //        var model = await _optionValueRepository.GetByIdAsync(cancellationToken, id);

    //        if (model != null)
    //        {
    //            ViewBag.Option = _optionRepository.TableNoTracking
    //                                 .Where(t => t.IsDeleted == false)
    //                                 .Select(x => new GetAllOption()
    //                                 {
    //                                     Id = x.Id,
    //                                     Name = x.Name,
    //                                 });

    //            var edit = new Edit()
    //            {
    //                Id = model.Id,
    //                Value = model.Value,
    //                Description = model.Description,
    //                OptionId = model.OptionId
    //            };

    //            return View(edit);
    //        }

    //        else
    //        {
    //            return NotFound();
    //        }

    //    }
    //    [HttpPost]
    //    public async Task<IActionResult> Edit(int id, Edit edit, CancellationToken cancellationToken)
    //    {

    //        var model = await _optionValueRepository.GetByIdAsync(cancellationToken, id);
    //        if (model == null)
    //        {
    //            return NotFound();
    //        }

    //        if (ModelState.IsValid)
    //        {
               
    //            model.Value = edit.Value;
    //            model.Description = edit.Description;
    //            model.OptionId = edit.OptionId;
    //            model.UpdateDate = DateTime.Now;

    //            await _optionValueRepository.UpdateAsync(model, cancellationToken);


    //            return RedirectToAction(nameof(Index));
    //        }

    //        return View(edit);

    //    }

    //    public async Task<IActionResult> Delete(int? id)
    //    {
    //        return View();
    //    }

    //    [HttpPost]
    //    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    //    {
    //        var model = await _optionValueRepository.TableNoTracking
    //                                   .FirstOrDefaultAsync(x => x.Id == id, HttpContext.RequestAborted);
    //        if (model != null)
    //        {
    //            model.IsDeleted = true;
    //            await _optionValueRepository.UpdateAsync(model, cancellationToken);

    //        }
    //        return RedirectToAction(nameof(Index));
    //    }

    //}
}