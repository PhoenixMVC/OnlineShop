using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Phoenix.Common.Utilities;
using Phoenix.Data.Repositories;
using Phoenix.Entities;
using Phoenix.ViewModels.AdminPanel.Category;
using System.Linq.Dynamic.Core;
using System.Threading;
using X.PagedList;


namespace Phoenix.OnlineShop.Admin.Controllers
{
    [AllowAnonymous]
    [Area("Admin")]
    public class CategoryController : Controller
    {
        private readonly IRepository<Category> _repository;
        private IWebHostEnvironment _hostingEnvironment;
        public CategoryController(IRepository<Category> repository, IWebHostEnvironment hostingEnvironment)
        {
            _repository = repository;
            _hostingEnvironment = hostingEnvironment;
        }

        public IActionResult Index(int? page, string sort, string searchString, int? pageSize)
        {
            var numberOfCategory = _repository.TableNoTracking.Count();
            if (numberOfCategory == 0)
            {
                var category = new Category()
                {
                    Name = "ندارد",
                    Slug = "",
                    MetaDescription = "",
                    MetaTitle = "",
                    ImageName = "",
                    ParentCategoryId = null,
                    Sort = 0,
                    IsDeleted = false,
                    ItemLevel = 0,
                    CreateDate = DateTime.Now
                };

                _repository.Add(category);

            }

            var pageIndex = (page ?? 1) - 1;
            var recordsPerPage = pageSize ?? 10;
            bool ascending = true;
            ViewData["pageSize"] = recordsPerPage;
            int i = 1;
            var searchResult = false;
            if (searchString == null)
                searchResult = true;
            var model = _repository.TableNoTracking
                                  .Where(t => (t.Name.Contains(searchString) ||
                                              searchResult) &&
                                              t.IsDeleted == false)
                                  .Select(x => new GetAllCategory()
                                  {
                                      Id = x.Id,
                                      Name = x.Name,
                                      ParentId = x.ParentCategoryId,
                                      ParentName = (x.ParentCategory.Name == null) ? "-----" : x.ParentCategory.Name,
                                      IsDeleted = x.IsDeleted,
                                      Slug = x.Slug,
                                      ImageName = x.ImageName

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

            var modelPagedList = new StaticPagedList<GetAllCategory>(model, pageIndex + 1, recordsPerPage, totalPostCount);
            return View(modelPagedList);
        }

        public async Task<IActionResult> Create(CancellationToken cancellationToken)
        {

            ViewBag.ParentCategory = _repository.TableNoTracking
                                                      .Where(c => c.IsDeleted == false)
                                                        .Select(x => new ParentCategory()
                                                        {
                                                            Id = x.Id,
                                                            Name = x.Name + "("+x.ParentCategory.Name+")",
                                                        });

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

                    var uploads = Path.Combine(_hostingEnvironment.WebRootPath, "images\\categories");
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


                var cat = _repository.TableNoTracking.Where(c => c.Id == create.ParentCategoryId).AsNoTracking().FirstOrDefault();

                var itemLevel = cat.ItemLevel + 1;



                Category category = new Category()
                {
                    Name = create.Name,
                    Slug = create.Slug?.GenerateSlug(),
                    MetaDescription = create.MetaDescription,
                    MetaTitle = create.MetaTitle,
                    ImageName = create.ImageName,
                    ParentCategoryId = create.ParentCategoryId,
                    Sort = create.Sort.ToInt(),
                    IsDeleted = false,
                    ItemLevel = itemLevel,
                    CreateDate = DateTime.Now
                };

                await _repository.AddAsync(category, cancellationToken);

                TempData["Message"] = "دسته جدید با موفقیت ثبت شد";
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
                ViewBag.ParentCategory = _repository.TableNoTracking
                                                      .Where(c => c.IsDeleted == false)
                                                        .Select(x => new ParentCategory()
                                                        {
                                                            Id = x.Id,
                                                            Name = x.Name,
                                                        });

                var edit = new Edit()
                {
                    Id = model.Id,
                    Name = model.Name,
                    Slug = model.Slug,
                    Sort = model.Sort.ToString(),
                    ImageName = model.ImageName,
                    MetaDescription = model.MetaDescription,
                    MetaTitle = model.MetaTitle,
                    ParentCategoryId = model.ParentCategoryId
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

                    var uploads = Path.Combine(_hostingEnvironment.WebRootPath, ".\\images\\categories");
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


                var cat = _repository.TableNoTracking.Where(c => c.Id == edit.ParentCategoryId).AsNoTracking().FirstOrDefault();

                var itemLevel = cat.ItemLevel + 1;

                if (edit.Sort == null)
                {
                    edit.Sort = "0";
                }
                model.Sort = edit.Sort.PersianToEnglish().ToInt();

                model.Name = edit.Name?.PersianToEnglish();
                model.Slug = edit.Slug;
                model.MetaDescription = edit.MetaDescription;
                model.MetaTitle = edit.MetaTitle;
                model.UpadteDate = DateTime.Now;
                model.ParentCategoryId = edit.ParentCategoryId;
                model.ItemLevel = itemLevel;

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