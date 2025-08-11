
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Phoenix.ViewModels.AdminPanel.Category
{
    public class Edit
    {   
        public int Id { get; set; }
        public string? Name { get; set; }       
        public string? MetaDescription { get; set; }
        public string? MetaTitle { get; set; }
        public string? ImageName { get; set; }
        public string? Slug { get; set; }
        public string? Sort { get; set; }
        public int ItemLevel { get; set; }
        public int? ParentCategoryId { get; set; }

        //  [UploadFileExtensions(".png,.jpg,.jpeg,.gif,.svg", ErrorMessage = "فایل ارسالی تصویر نمی باشد")]
        [DataType(DataType.Upload)]
        public IFormFile? ImageNameUpload { get; set; }
    }

}
