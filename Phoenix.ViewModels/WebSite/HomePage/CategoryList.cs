using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Phoenix.ViewModels.WebSite.HomePage
{
    public class CategoryList
    {
        public int Id {  get; set; }
        public string? Name { get; set; }
        public string? MetaDescription { get; set; }
        public string? MetaTitle { get; set; }
        public string? ImageName { get; set; }
        public string? Slug { get; set; }
        public int Sort { get; set; }
        public int ItemLevel { get; set; }
        public bool IsDeleted { get; set; }
        public int? ParentCategoryId { get; set; }
    }
}
