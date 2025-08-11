using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Phoenix.ViewModels.AdminPanel.ProductMedia
{
    public class Create
    {
        public IFormFile MediaUpload { get; set; }
        public bool IsImage { get; set; }
        public bool IsVideo { get; set; }
        public bool IsDefault { get; set; }
        public int ProductId { get; set; }
        public string? MediaName { get; set; }
        public string? Description { get; set; }

    }
}
