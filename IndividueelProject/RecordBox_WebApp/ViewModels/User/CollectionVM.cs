namespace RecordBox_WebApp.ViewModels.User
{
    public record CollectionVM
    {
        public List<CollectionItemVM> CollectionItems { get; init; } = [];
    }
}
