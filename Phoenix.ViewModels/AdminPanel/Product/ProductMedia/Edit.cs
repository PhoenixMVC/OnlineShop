using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Phoenix.ViewModels.AdminPanel.ProductMedia
{
    public class Edit
    {
        public bool IsImage { get; set; }
        public bool IsVideo { get; set; }
        public bool IsDefault { get; set; }
        public int Id { get; set; }
        public string? Description { get; set; }

    }
}
