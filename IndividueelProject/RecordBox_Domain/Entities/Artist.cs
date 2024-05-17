namespace RecordBox_Domain.Entities
{
    public class Artist
    {
        private readonly List<Release> _releasesAsMainArtist;
        private readonly List<Release> _releasesAsFeaturedArtist;

        public Guid ArtistId { get; private set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public IReadOnlyList<Release> ReleasesAsMainArtist { get { return _releasesAsMainArtist; } }
        public IReadOnlyList<Release> ReleasesAsFeaturedArtist { get { return _releasesAsFeaturedArtist; } }

        public Artist(Guid artistId, string name, string? description, string? imageUrl)
        {
            ArtistId = artistId;
            Name = name;
            Description = description;
            ImageUrl = imageUrl;
            _releasesAsMainArtist = new List<Release>();
            _releasesAsFeaturedArtist = new List<Release>();
        }

        public bool CanBeDeleted()
        {
            return _releasesAsMainArtist.Count == 0 && _releasesAsFeaturedArtist.Count == 0;
        }

        public void AddReleaseAsMainArtist(Release release)
        {
            _releasesAsMainArtist.Add(release);

        }

        public void AddReleaseAsFeaturedArtist(Release release)
        {
            _releasesAsFeaturedArtist.Add(release);
        }

        public override bool Equals(object? obj)
        {
            return obj is Artist artist &&
                   ArtistId.Equals(artist.ArtistId);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(ArtistId);
        }
    }
}
