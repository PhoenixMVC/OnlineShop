using System.ComponentModel.DataAnnotations;

namespace Phoenix.ViewModels.AdminPanel.HomeInformation
{
    public class GetAllProductForLastBox
    {
        public int Id { get; set; }
        public int RowNumber { get; set; }
        public string? PersianName { get; set; }
        public string? ImageName { get; set; }
        public string? Code { get; set; }
        public bool IsAddedList { get; set; }

    }
}
