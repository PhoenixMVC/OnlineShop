
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Phoenix.ViewModels.AdminPanel.Brand
{
    public class Edit
    {   
        public int Id { get; set; }
        public string? PersianName { get; set; }
        public string? EnglishName { get; set; }
        public string? Description { get; set; }
        public string? ImageName { get; set; }

        //  [UploadFileExtensions(".png,.jpg,.jpeg,.gif,.svg", ErrorMessage = "فایل ارسالی تصویر نمی باشد")]
        [DataType(DataType.Upload)]
        public IFormFile? ImageNameUpload { get; set; }
    }

}
