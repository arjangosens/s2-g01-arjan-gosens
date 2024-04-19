using RecordBox_Application.DataTransferObjects.ReleaseVariant;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Application.Interfaces
{
    public interface IReleaseVariantDal
    {
        List<ReleaseVariantCollectionItemDto> GetByRelease(Guid releaseId);
        ReleaseVariantDto? GetById(Guid id);
        void Create(ReleaseVariantDto releaseVariant);
        void Update(ReleaseVariantDto releaseVariant);
        void Delete(Guid id);
    }
}
