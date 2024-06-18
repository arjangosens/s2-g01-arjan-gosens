using RecordBox_Application.DataTransferObjects.Common;
using RecordBox_Application.DataTransferObjects.Release;
using RecordBox_Application.DataTransferObjects.ReleaseArtist;
using RecordBox_Domain.Entities;

namespace RecordBox_Application.Interfaces
{
    public interface IReleaseDal
    {
        DataResult<List<ReleaseCollectionItemDto>> GetAll(ReleaseFilterDto filterDto, PaginationDto paginationDto);
        DataResult<int> GetAllCount(ReleaseFilterDto filterDto);
        DataResult<List<ReleaseCollectionItemDto>> GetByArtist(Guid artistId, bool? isMainArtist);
        DataResult<ReleaseDto?> GetById(Guid id);
        Result Create(ReleaseCreationDto release);
        Result Update(ReleaseDto release);
        Result Delete(Guid id);
        Result AddArtist(ReleaseArtistCreationDto releaseArtist);
        Result RemoveArtist(Guid releaseId, Guid artistId);
    }
}
