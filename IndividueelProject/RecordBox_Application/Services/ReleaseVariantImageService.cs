using RecordBox_Application.DataTransferObjects.ReleaseVariantImage;
using RecordBox_Application.Interfaces;
using RecordBox_Application.Mappers;
using RecordBox_Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Application.Services
{
    public class ReleaseVariantImageService
    {
        private readonly IReleaseVariantImageDal _releaseVariantImageDal;

        public ReleaseVariantImageService(IReleaseVariantImageDal releaseVariantImageDal)
        {
            _releaseVariantImageDal = releaseVariantImageDal;
        }

        public byte[]? GetImageData(Guid rvImageId)
        {
            return _releaseVariantImageDal.GetImageData(rvImageId);
        }

        public ReleaseVariantImage? GetInfo(Guid rvImageId)
        {
            ReleaseVariantImage? releaseVariantImage = null;
            ReleaseVariantImageInfoDto? releaseVariantImageInfoDto = _releaseVariantImageDal.GetInfoById(rvImageId);

            if (releaseVariantImageInfoDto != null)
            {
                releaseVariantImage = ReleaseVariantImageMapper.ToDomain(releaseVariantImageInfoDto);
            }

            return releaseVariantImage;
        }
    }
}
