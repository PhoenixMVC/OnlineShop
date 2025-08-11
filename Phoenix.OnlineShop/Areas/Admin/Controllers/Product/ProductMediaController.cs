using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Phoenix.Data.Repositories;
using Phoenix.Entities;
using Phoenix.ViewModels.AdminPanel.ProductMedia;
using System.Linq.Dynamic.Core;
using X.PagedList;


namespace Phoenix.OnlineShop.Admin.Controllers
{
    [AllowAnonymous]
    [Area("Admin")]
    public class ProductMediaController : Controller
    {
        private readonly IRepository<ProductMedia> _repository;
        private IWebHostEnvironment _hostingEnvironment;
        public ProductMediaController(IRepository<ProductMedia> repository, IWebHostEnvironment hostingEnvironment)
        {
            _repository = repository;
            _hostingEnvironment = hostingEnvironment;
        }
        public IActionResult Index(int productId)
        {
            ViewBag.ProductId = productId;
            var model = _repository.TableNoTracking
                                   .Where(t => t.IsDeleted == false && t.ProductId==productId)
                                   .Select(x => new GetAllMedia()
                                   {
                                       Id = x.Id,
                                       Description = x.Description,
                                       MediaName = x.MediaName,
                                       ImageOrVideo = (x.IsImage == true)? "تصویر" : "ویدئو",
                                       IsDefault = (x.IsDefault == true) ? "تصویر پیش فرض" : "",
                                       CreateDate = x.CreateDate
                                   });
            var t =model.Count();
            return View(model);
        }

        public async Task<IActionResult> Create(int id)
        {
            ViewBag.ProductId = id;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Create create, CancellationToken cancellationToken)
        {

            if (ModelState.IsValid)
            {
                if (create.MediaUpload != null && !string.IsNullOrEmpty(create.MediaUpload.FileName) && create.MediaUpload.Length > 0)
                {
                    string filename = "";
                    filename = create.MediaUpload.FileName.ToLower();

                    var uploads = Path.Combine(_hostingEnvironment.WebRootPath, "images\\products");
                    if (!Directory.Exists(uploads))
                    {
                        Directory.CreateDirectory(uploads);
                    }
                    using (var fileStream = new FileStream(Path.Combine(uploads, filename), FileMode.Create))
                    {
                        await create.MediaUpload.CopyToAsync(fileStream);
                        create.MediaName = filename;
                    }
                }

                var model = new ProductMedia()
                {
                    MediaName = create.MediaName,
                    ProductId = create.ProductId,
                    Description = create.Description,
                    IsDeleted = false,
                    IsDefault = create.IsDefault,
                    IsImage = create.IsImage,
                    IsVideo = create.IsVideo,
                    CreateDate = DateTime.Now
                };

                await _repository.AddAsync(model, cancellationToken);

                TempData["Message"] = "مدیا جدید با موفقیت ثبت شد";
                TempData["Style"] = "alert alert-success";

                return RedirectToAction("Index", new { productId = create.ProductId });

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
                    Description = model.Description,
                    IsDefault=model.IsDefault,
                    IsImage = model.IsImage,
                    IsVideo = model.IsVideo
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
               
                model.Description = edit.Description;
                model.IsDefault = edit.IsDefault;
                model.IsVideo = edit.IsVideo;
                model.IsImage = edit.IsImage;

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