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
        List<ReleaseVariantCollectionItemDto> GetByUser(Guid userId);
        void Create(ReleaseVariantDto releaseVariant);
        void Update(ReleaseVariantDto releaseVariant);
        void Delete(Guid id);
        void AddToCollection(Guid userId, Guid releaseVariantId);
        void RemoveFromCollection(Guid userId, Guid releaseVariantId);
        bool CheckIfInCollection(Guid userId, Guid releaseVariantId);
    }
}
