using RecordBox_Domain.Entities;
using RecordBox_Application.DataTransferObjects.Artist;

namespace RecordBox_Application.Interfaces
{
    public interface IArtistDal
    {
        DataResult<List<ArtistDto>> GetAll(ArtistFilterDto filterDto);
        DataResult<List<ArtistDto>> GetByRelease(Guid releaseId, bool? isMainArtist);
        DataResult<ArtistDto?> GetById(Guid id);
        Result Create(ArtistDto artist);
        Result Update(ArtistDto artist);
        Result Delete(Guid id);
    }
}