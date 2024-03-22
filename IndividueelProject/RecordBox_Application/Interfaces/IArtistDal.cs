using RecordBox_Application.DataTransferObjects.Artist;

namespace RecordBox_Application.Interfaces
{
    public interface IArtistDal
    {
        List<ArtistDTO> GetAll();
        ArtistDTO? GetById(Guid id);
        void Create(ArtistDTO artist);
        void Update(ArtistDTO artist);
        void Delete(Guid id);
    }
}