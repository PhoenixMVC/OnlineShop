using System;
using System.ComponentModel.DataAnnotations;

namespace Phoenix.ViewModels.AdminPanel.ProductMedia
{
    public class GetAllMedia
    {
        public int Id { get; set; }

        public string? MediaName { get; set; }
        public string? Description { get; set; }

        public string? ImageOrVideo { get; set; }
        public string? IsDefault { get; set; }
        public DateTime CreateDate { get; set; }

    }
}
