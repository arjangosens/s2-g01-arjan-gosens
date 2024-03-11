using RecordBox_Application.DataTransferObjects;

namespace RecordBox_Application.Interfaces
{
    public interface IArtistRepository
    {
        List<ArtistDTO> GetAll();
        ArtistDTO? GetById(Guid id);
    }
}