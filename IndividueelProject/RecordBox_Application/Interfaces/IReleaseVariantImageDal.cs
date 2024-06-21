using RecordBox_Application.DataTransferObjects.ReleaseVariantImage;
using RecordBox_Domain.Entities;

namespace RecordBox_Application.Interfaces
{
    public interface IReleaseVariantImageDal
    {
        DataResult<ReleaseVariantImageInfoDto?> GetInfoById(Guid id);
        DataResult<byte[]?> GetImageData(Guid id);
        DataResult<List<ReleaseVariantImageInfoDto>> GetByReleaseVariantId(Guid releaseVariantId, bool thumbnailOnly = false);
        Result Create(ReleaseVariantImageCreationDto releaseVariantImage);
        Result Update(ReleaseVariantImageUpdateDto releaseVariantImage);
        Result Delete(Guid id);
    }
}
