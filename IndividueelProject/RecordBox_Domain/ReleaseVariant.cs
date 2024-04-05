using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Domain
{
    public class ReleaseVariant
    {
        private Guid _releaseVariantId;
        private Release _release;
        private ReleaseFormat _format;
        private DateOnly _releaseDate;
        private string _location;
        private string? _barcode;
        private string? _notes;
        private string? _color;
        private int? _rpm;
        private bool? _is180Gram;
        private List<ReleaseVariantImage> _images;

        public Guid ReleaseVariantId { get { return _releaseVariantId; } private set { _releaseVariantId = value; } }
        public Release Release { get { return _release; } private set { _release = value; } }
        public ReleaseFormat Format { get { return _format; } set { _format = value; } }
        public DateOnly ReleaseDate { get { return _releaseDate; } set { _releaseDate = value; } }
        public string Location { get { return _location; } set { _location = value; } }
        public string? Barcode { get { return _barcode; } set { _barcode = value; } }
        public string? Notes { get { return _notes; } set { _notes = value; } }
        public string? Color { get { return _color; } set { _color = value; } }
        public int? Rpm { get { return _rpm; } set { _rpm = value; } }
        public bool? Is180Gram { get { return _is180Gram; } set { _is180Gram = value; } }
        public IReadOnlyList<ReleaseVariantImage> Images { get { return _images; } }

        public ReleaseVariant(Guid releaseVariantId, Release release, ReleaseFormat format, DateOnly releaseDate, string location)
        {
            _releaseVariantId = releaseVariantId;
            _release = release;
            _format = format;
            _releaseDate = releaseDate;
            _location = location;
            _images = new List<ReleaseVariantImage>();
        }

        public void AddImage(ReleaseVariantImage image)
        {
            _images.Add(image);
        }

        public void RemoveImage(ReleaseVariantImage image)
        {
            _images.Remove(image);
        }
    }
}