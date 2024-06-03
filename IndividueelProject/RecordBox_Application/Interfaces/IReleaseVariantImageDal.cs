using RecordBox_Application.DataTransferObjects.ReleaseVariantImage;
using RecordBox_Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
