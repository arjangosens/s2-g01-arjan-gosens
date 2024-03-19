using RecordBox_Application.DataTransferObjects.Release;
using RecordBox_Application.DataTransferObjects.ReleaseArtist;

namespace RecordBox_Application.Interfaces
{
    public interface IReleaseRepository
    {
        List<ReleaseCollectiontemDTO> GetAll();
        List<ReleaseCollectiontemDTO> GetByArtist(Guid artistId, bool? isMainArtist);
        ReleaseDTO? GetById(Guid id);
        void Create(ReleaseCreationDTO release);
        void Update(ReleaseDTO release);
        void Delete(Guid id);
        void AddArtist(ReleaseArtistCreationDTO releaseArtist);
        void RemoveArtist(Guid releaseId, Guid artistId);
    }
}
