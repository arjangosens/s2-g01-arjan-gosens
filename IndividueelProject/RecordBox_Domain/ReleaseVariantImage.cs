using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Domain
{
    public class ReleaseVariantImage
    {
        public Guid RvImageId { get; private set; }
        public Guid ReleaseVariantId { get; private set; }
        public string Name { get; set; }
        public bool IsThumbnail { get; set; }
        public byte[]? Data { get; set; }

        public ReleaseVariantImage(Guid rvImageId, Guid releaseVariantId, string name, bool isThumbnail) {
            RvImageId = rvImageId;
            ReleaseVariantId = releaseVariantId;
            Name = name;
            IsThumbnail = isThumbnail;
        }
    }
}
