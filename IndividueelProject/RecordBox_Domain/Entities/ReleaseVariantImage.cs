using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Domain.Entities
{
    public class ReleaseVariantImage
    {
        public Guid RvImageId { get; private set; }
        public Guid ReleaseVariantId { get; private set; }
        public string Name { get; set; }
        public bool IsThumbnail { get; set; }
        public byte[]? Data { get; set; }

        public ReleaseVariantImage(Guid rvImageId, Guid releaseVariantId, string name, bool isThumbnail)
        {
            RvImageId = rvImageId;
            ReleaseVariantId = releaseVariantId;
            Name = name;
            IsThumbnail = isThumbnail;
        }

        public override bool Equals(object? obj)
        {

            bool isEqual = false;
            if (obj is ReleaseVariantImage image)
            {
                if (RvImageId.Equals(image.RvImageId))
                {
                    isEqual = true;
                }
                else if (ReleaseVariantId.Equals(image.ReleaseVariantId) && Name == image.Name)
                {
                    isEqual = true;
                }
            }

            return isEqual;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(RvImageId, ReleaseVariantId, Name);
        }
    }
}
