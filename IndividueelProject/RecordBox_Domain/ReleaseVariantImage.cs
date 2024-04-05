using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Domain
{
    public class ReleaseVariantImage
    {
        private Guid _rvImageId;
        private string _name;
        private bool _isThumbnail;
        private byte[] _data;

        public Guid RvImageId { get { return _rvImageId; } private set { _rvImageId = value; } }
        public string Name { get { return _name; } set { _name = value; } }
        public bool IsThumbnail { get { return _isThumbnail; } set { _isThumbnail = value; } }
        public byte[] Data { get { return _data; } set { _data = value; } }

        public ReleaseVariantImage(Guid rvImageId, string name, bool isThumbnail, byte[] data) {
            _rvImageId = rvImageId;
            _name = name;
            _isThumbnail = isThumbnail;
            _data = data;
        }
    }
}
