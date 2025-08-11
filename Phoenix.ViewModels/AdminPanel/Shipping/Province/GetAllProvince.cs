namespace Phoenix.ViewModels.AdminPanel.Province
{
    public class GetAllProvince
    {
        public int Id { get; set; }
        public int RowNumber { get; set; }
        public string? Name { get; set; }

        public string? Latitude { get; set; }

        public string? Longitude { get; set; }

        public short AreaCode { get; set; }
    }
}
