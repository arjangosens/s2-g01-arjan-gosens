using RecordBox_Application.DataTransferObjects.ReleaseVariant;
using RecordBox_Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Application.Interfaces
{
    public interface IReleaseVariantDal
    {
        DataResult<List<ReleaseVariantCollectionItemDto>> GetByRelease(Guid releaseId);
        DataResult<ReleaseVariantDto?> GetById(Guid id);
        DataResult<List<ReleaseVariantCollectionItemDto>> GetByUser(Guid userId);
        Result Create(ReleaseVariantDto releaseVariant);
        Result Update(ReleaseVariantDto releaseVariant);
        Result Delete(Guid id);
        Result AddToCollection(Guid userId, Guid releaseVariantId);
        Result RemoveFromCollection(Guid userId, Guid releaseVariantId);
        DataResult<bool> CheckIfInCollection(Guid userId, Guid releaseVariantId);
    }
}
