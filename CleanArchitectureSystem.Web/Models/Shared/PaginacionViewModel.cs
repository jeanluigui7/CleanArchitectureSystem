namespace CleanArchitectureSystem.Web.Models.Shared
{
    public class PaginacionViewModel
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalRecords { get; set; }

        public int TotalPages =>
            PageSize == 0 ? 0 : (int)Math.Ceiling((double)TotalRecords / PageSize);
    }
}
