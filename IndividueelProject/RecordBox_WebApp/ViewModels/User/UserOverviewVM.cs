namespace RecordBox_WebApp.ViewModels.User
{
    public record UserOverviewVM
    {
        public List<UserItemVM> Users { get; init; } = [];
        public UserFilterVM? Filter { get; init; } = new();
        public LoggedInUserVM? LoggedInUser { get; init; }
    }
}
