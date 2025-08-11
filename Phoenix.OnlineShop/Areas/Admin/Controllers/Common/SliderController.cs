using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Phoenix.Common.Utilities;
using Phoenix.Data.Repositories;
using Phoenix.Entities;
using Phoenix.ViewModels.AdminPanel.Slider;
using System.Linq.Dynamic.Core;
using System.Threading;
using X.PagedList;


namespace Phoenix.OnlineShop.Admin.Controllers
{
    [AllowAnonymous]
    [Area("Admin")]
    public class SliderController : Controller
    {
        private readonly IRepository<Slider> _repository;
        private IWebHostEnvironment _hostingEnvironment;
        public SliderController(IRepository<Slider> repository, IWebHostEnvironment hostingEnvironment)
        {
            _repository = repository;
            _hostingEnvironment = hostingEnvironment;
        }

        public IActionResult Index()
        {          
            var model = _repository.TableNoTracking
                                  .Where(t => t.IsDeleted == false)
                                  .Select(x => new GetAllSlider()
                                  {
                                      Id = x.Id,
                                      Title = x.Title,
                                      ImageName = x.ImageName

                                  });

            var i = 1;
            var tempModel = model.ToList();
            foreach (var item in tempModel)
            {
                item.RowNumber = i++;
            }
                  return View(tempModel);
        }

        public async Task<IActionResult> Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Create create, CancellationToken cancellationToken)
        {
            if (create.Sort == null)
            {
                create.Sort = "0";
            }

            if (ModelState.IsValid)
            {
                if (create.ImageNameUpload != null && !string.IsNullOrEmpty(create.ImageNameUpload.FileName) && create.ImageNameUpload.Length > 0)
                {
                    string filename = "";
                    filename = create.ImageNameUpload.FileName.ToLower();

                    var uploads = Path.Combine(_hostingEnvironment.WebRootPath, "images\\sliders");
                    if (!Directory.Exists(uploads))
                    {
                        Directory.CreateDirectory(uploads);
                    }
                    using (var fileStream = new FileStream(Path.Combine(uploads, filename), FileMode.Create))
                    {
                        await create.ImageNameUpload.CopyToAsync(fileStream);
                        create.ImageName = filename;
                    }
                }
                var model = _repository.TableNoTracking
                                  .Where(t => t.IsDeleted == false);
                if (model.Count() == 1)
                {
                    model.First().IsDeleted = true;
                    await _repository.UpdateAsync(model.First(), cancellationToken);
                }
                var slider = new Slider()
                {
                    Title = create.Title,
                    ImageName = create.ImageName,
                    Sort = create.Sort.ToInt(),
                    IsDeleted = false,
                    CreateDate = DateTime.Now
                };

                await _repository.AddAsync(slider, cancellationToken);

                TempData["Message"] = "تصویر جدید با موفقیت ثبت شد";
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
                    Title = model.Title,
                    Sort = model.Sort.ToString(),
                    ImageName = model.ImageName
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
                if (edit.ImageNameUpload != null && !string.IsNullOrEmpty(edit.ImageNameUpload.FileName) && edit.ImageNameUpload.Length > 0)
                {
                    string filename = "";
                    filename = edit.ImageNameUpload.FileName.ToLower();

                    var uploads = Path.Combine(_hostingEnvironment.WebRootPath, ".\\images\\sliders");
                    if (!Directory.Exists(uploads))
                    {
                        Directory.CreateDirectory(uploads);
                    }
                    using (var fileStream = new FileStream(Path.Combine(uploads, filename), FileMode.Create))
                    {
                        await edit.ImageNameUpload.CopyToAsync(fileStream);
                        model.ImageName = filename;
                    }

                }

                if (edit.Sort == null)
                {
                    edit.Sort = "0";
                }
                model.Sort = edit.Sort.PersianToEnglish().ToInt();

                model.Title = edit.Title?.PersianToEnglish();
                
                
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