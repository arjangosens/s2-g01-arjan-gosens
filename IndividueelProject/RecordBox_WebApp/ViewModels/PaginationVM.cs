namespace RecordBox_WebApp.ViewModels
{
    public class PaginationVM
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalItems { get; set; } = 50;
        public int TotalPages { get; set; } = 5;
    }
}
