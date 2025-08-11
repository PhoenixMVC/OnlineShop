namespace Phoenix.ViewModels.AdminPanel.Role
{
    public class GetAllRouteForAdmin
    {
        public int Id { get; set; }
        public string? ShowAdminDescription { get; set; }

        public bool? IsAthorized { get; set; } = false;
    }
}
