namespace RecordBox_Application.DataTransferObjects.Common
{
    public record PaginationDto
    {
        public int ItemsPerPage { get; init; } = 20;
        public int PageNumber { get; init; } = 1;
    }
}
