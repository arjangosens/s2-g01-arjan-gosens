namespace RecordBox_WebApp.ViewModels.Error
{
    public record ServerErrorVM
    {
        public required string Message { get; init; }
    }
}
