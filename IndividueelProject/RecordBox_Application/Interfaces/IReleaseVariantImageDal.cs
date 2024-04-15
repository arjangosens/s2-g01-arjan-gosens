using RecordBox_Application.DataTransferObjects.ReleaseVariantImage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Application.Interfaces
{
    public interface IReleaseVariantImageDal
    {
        ReleaseVariantImageInfoDto? GetInfoById(Guid id);
        byte[]? GetImageData(Guid id);
        List<ReleaseVariantImageInfoDto> GetByReleaseVariantId(Guid releaseVariantId, bool thumbnailOnly = false);
        void Create(ReleaseVariantImageCreationDto releaseVariantImage);
        void Update(ReleaseVariantImageUpdateDto releaseVariantImage);
        void Delete(Guid id);
    }
}
