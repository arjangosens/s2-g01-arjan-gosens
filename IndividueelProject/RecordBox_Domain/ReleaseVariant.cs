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
            if (!_images.Contains(image))
            {
                _images.Add(image);
            }
            else
            {
                throw new InvalidOperationException("Image already exists in release variant");
            }
        }

        public void RemoveImage(ReleaseVariantImage image)
        {
            if (_images.Contains(image))
            {
                _images.Remove(image);
            }
            else
            {
                throw new KeyNotFoundException("Image not found in release variant");
            }
        }

        public override bool Equals(object? obj)
        {
            bool isEqual = false;
            if (obj is ReleaseVariant variant)
            {
                if (ReleaseVariantId.Equals(variant.ReleaseVariantId))
                {
                    isEqual = true;
                }
                else if (Release != null && variant.Release != null && Release.ReleaseId == variant.Release.ReleaseId &&
                    Format == variant.Format && ReleaseDate.Equals(variant.ReleaseDate) &&
                    Location == variant.Location)
                {
                    isEqual = true;
                }
            }

            return isEqual;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(ReleaseVariantId, Release, Format, ReleaseDate, Location);
        }
    }
}