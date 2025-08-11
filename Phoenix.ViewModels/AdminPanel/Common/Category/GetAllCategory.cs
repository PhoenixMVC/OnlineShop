namespace Phoenix.ViewModels.AdminPanel.Category
{
    public class GetAllCategory
    {
        public int Id { get; set; }
        public int RowNumber { get; set; }
        public string? Name { get; set; }
        public string? ParentName { get; set; }
        public int? ParentId { get; set; }
        public string? ImageName { get; set; }
        public string? Slug { get; set; }
        public bool IsDeleted { get; set; }
    }
}
