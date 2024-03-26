using RecordBox_Application.DataTransferObjects.Artist;

namespace RecordBox_Application.Interfaces
{
    public interface IArtistDal
    {
        List<ArtistDTO> GetAll();
        List<ArtistDTO> GetByRelease(Guid releaseId, bool? isMainArtist);
        ArtistDTO? GetById(Guid id);
        void Create(ArtistDTO artist);
        void Update(ArtistDTO artist);
        void Delete(Guid id);
    }
}