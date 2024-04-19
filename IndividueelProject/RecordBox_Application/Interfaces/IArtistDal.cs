using RecordBox_Application.DataTransferObjects.Artist;

namespace RecordBox_Application.Interfaces
{
    public interface IArtistDal
    {
        List<ArtistDto> GetAll();
        List<ArtistDto> GetByRelease(Guid releaseId, bool? isMainArtist);
        ArtistDto? GetById(Guid id);
        void Create(ArtistDto artist);
        void Update(ArtistDto artist);
        void Delete(Guid id);
    }
}