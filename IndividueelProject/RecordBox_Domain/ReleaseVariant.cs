using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Domain
{
    public class ReleaseVariant
    {
        private readonly List<ReleaseVariantImage> _images;

        public Guid ReleaseVariantId { get; private set; }
        public Release Release { get; set; }
        public ReleaseFormat Format { get; set; }
        public DateOnly ReleaseDate { get; set; }
        public string Location { get; set; }
        public string? Barcode { get; set; }
        public string? Notes { get; set; }
        public string? Color { get; set; }
        public int? Rpm { get; set; }
        public bool? Is180Gram { get; set; }
        public IReadOnlyList<ReleaseVariantImage> Images { get { return _images; } }

        public ReleaseVariant(Guid releaseVariantId, Release release, ReleaseFormat format, DateOnly releaseDate, string location)
        {
            ReleaseVariantId = releaseVariantId;
            Release = release;
            Format = format;
            ReleaseDate = releaseDate;
            Location = location;
            _images = [];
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