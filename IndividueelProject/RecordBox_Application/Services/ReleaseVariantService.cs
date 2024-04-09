using RecordBox_Application.DataTransferObjects.Release;
using RecordBox_Application.DataTransferObjects.ReleaseVariant;
using RecordBox_Application.Interfaces;
using RecordBox_Application.Mappers;
using RecordBox_Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Application.Services
{
    public class ReleaseVariantService
    {
        private readonly IReleaseVariantDal _releaseVariantDal;
        private readonly IReleaseDal _releaseDal;

        public ReleaseVariantService(IReleaseVariantDal releaseVariantDal, IReleaseDal releaseDal)
        {
            _releaseVariantDal = releaseVariantDal;
            _releaseDal = releaseDal;
        }

        public List<ReleaseVariant> GetByRelease(Release release)
        {
            List<ReleaseVariant> releaseVariants = [];

            List<ReleaseVariantCollectionItemDto> releaseVariantDTOs = _releaseVariantDal.GetByRelease(release.ReleaseId);

            foreach (ReleaseVariantCollectionItemDto dto in releaseVariantDTOs)
            {
                releaseVariants.Add(ReleaseVariantMapper.ToDomain(dto, release));
            }

            return releaseVariants;
        }

        public ReleaseVariant? GetById(Guid id)
        {
            ReleaseVariant? releaseVariant = null;
            ReleaseVariantDto? releaseVariantDTO = _releaseVariantDal.GetById(id);

            if (releaseVariantDTO != null)
            {
                ReleaseDto? releaseDto = _releaseDal.GetById(releaseVariantDTO.ReleaseId);
                if (releaseDto != null)
                {
                    Release? release = ReleaseMapper.ToDomain(releaseDto);
                    releaseVariant = ReleaseVariantMapper.ToDomain(releaseVariantDTO, release);
                }
                else
                {
                    throw new ArgumentException("Release not found for ReleaseVariant");
                }
            }

            return releaseVariant;
        }

        public void Create(ReleaseVariant releaseVariant)
        {
            _releaseVariantDal.Create(ReleaseVariantMapper.ToReleaseVariantDto(releaseVariant));
        }

        public void Update(ReleaseVariant releaseVariant)
        {
            _releaseVariantDal.Update(ReleaseVariantMapper.ToReleaseVariantDto(releaseVariant));
        }

        public void Delete(Guid id)
        {
            _releaseVariantDal.Delete(id);
        }
    }
}
