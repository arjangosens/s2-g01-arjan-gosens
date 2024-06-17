using RecordBox_Application.DataTransferObjects.ReleaseVariantImage;
using RecordBox_Application.Interfaces;
using RecordBox_Application.MapperExtensions;
using RecordBox_Application.Utilities;
using RecordBox_Domain.Entities;
using RecordBox_Domain.Enums;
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

        public DataResult<byte[]?> GetImageData(Guid rvImageId)
        {
            return _releaseVariantImageDal.GetImageData(rvImageId);
        }

        public DataResult<ReleaseVariantImage?> GetInfo(Guid rvImageId)
        {
            DataResult<ReleaseVariantImage?> result;
            DataResult<ReleaseVariantImageInfoDto?> releaseVariantImageInfoDto = _releaseVariantImageDal.GetInfoById(rvImageId);

            if (releaseVariantImageInfoDto.IsSuccessWithData())
            {
                ReleaseVariantImage? releaseVariantImage = releaseVariantImageInfoDto.Data!.ToDomain();
                result = ValidationUtils.ValidateRVImage(releaseVariantImage).ToDataResult(releaseVariantImage);
            }
            else
            {
                result = DataResult<ReleaseVariantImage?>.FailureResult(releaseVariantImageInfoDto.ErrorMessage ?? ErrorMessage.GenericError);
            }

            return result;
        }
    }
}
