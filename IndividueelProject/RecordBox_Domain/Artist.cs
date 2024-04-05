namespace RecordBox_Domain
{
    public class Artist
    {
        private Guid _artistId;
        private string _name;
        private string? _description;
        private string? _imageUrl;

        private List<Release> _releasesAsMainArtist;
        private List<Release> _releasesAsFeaturedArtist;

        public Guid ArtistId { get { return _artistId; } private set { _artistId = value; } }
        public string Name { get { return _name; } set { _name = value; } }
        public string? Description { get { return _description; } set { _description = value; } }
        public string? ImageUrl { get { return _imageUrl; } set { _imageUrl = value; } }
        public IReadOnlyList<Release> ReleasesAsMainArtist { get { return _releasesAsMainArtist; } }
        public IReadOnlyList<Release> ReleasesAsFeaturedArtist { get { return _releasesAsFeaturedArtist; } }

        public Artist(Guid artistId, string name, string? description, string? imageUrl)
        {
            _artistId = artistId;
            _name = name;
            _description = description;
            _imageUrl = imageUrl;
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
    }
}
