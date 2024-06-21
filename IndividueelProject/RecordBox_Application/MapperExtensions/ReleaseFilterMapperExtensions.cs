using RecordBox_Application.DataTransferObjects.Release;
using RecordBox_Domain.Entities;

namespace RecordBox_Application.MapperExtensions
{
    public static class ReleaseFilterMapperExtensions
    {
        public static ReleaseFilterDto ToDto(this ReleaseFilter releaseFilter)
        {
            return new ReleaseFilterDto()
            {
                Name = releaseFilter.Name,
                ReleaseType = releaseFilter.ReleaseType,
                Genre = releaseFilter.Genre,
                ArtistId = releaseFilter.ArtistId,
                SortField = releaseFilter.SortField,
                SortOrderAsc = releaseFilter.SortOrderAsc
            };
        }
    }
}
