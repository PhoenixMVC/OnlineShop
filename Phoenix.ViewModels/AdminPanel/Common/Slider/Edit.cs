
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Phoenix.ViewModels.AdminPanel.Slider
{
    public class Edit
    {   
        public int Id { get; set; }
        public string? Title { get; set; }       
        public string? ImageName { get; set; }
        public string? Sort { get; set; }

        //  [UploadFileExtensions(".png,.jpg,.jpeg,.gif,.svg", ErrorMessage = "فایل ارسالی تصویر نمی باشد")]
        [DataType(DataType.Upload)]
        public IFormFile? ImageNameUpload { get; set; }
    }

}
