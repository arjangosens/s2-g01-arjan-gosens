using RecordBox_Application.DataTransferObjects.Release;
using RecordBox_Application.DataTransferObjects.ReleaseArtist;

namespace RecordBox_Application.Interfaces
{
    public interface IReleaseDal
    {
        List<ReleaseCollectionItemDto> GetAll();
        List<ReleaseCollectionItemDto> GetByArtist(Guid artistId, bool? isMainArtist);
        ReleaseDto? GetById(Guid id);
        void Create(ReleaseCreationDto release);
        void Update(ReleaseDto release);
        void Delete(Guid id);
        void AddArtist(ReleaseArtistCreationDto releaseArtist);
        void RemoveArtist(Guid releaseId, Guid artistId);
    }
}
