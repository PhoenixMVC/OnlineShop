namespace Phoenix.ViewModels.AdminPanel.AllRoute
{
    public class GetAllRoute
    {
        public int Id { get; set; }
        public int RowNumber { get; set; }
        public string? Path { get; set; }

        public bool ShowAdmin { get; set; } = false;
        public string? ShowAdminDescription { get; set; }
    }
}
