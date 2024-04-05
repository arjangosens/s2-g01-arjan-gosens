using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Domain
{
    public class Release
    {
        private Guid _releaseId;
        private string _name;
        private ReleaseType _releaseType;
        private DateOnly? _releaseDate;
        private string? _imageUrl;
        private string? _genre;
        private List<string> _songs;
        
        private List<Artist> _mainArtists;
        private List<Artist> _featuredArtists;

        private List<ReleaseVariant> _variants;

        public Guid ReleaseId { get { return _releaseId; } private set { _releaseId = value;  } }
        public string Name { get { return _name; } set { _name = value; } }
        public ReleaseType ReleaseType { get { return _releaseType; } set { _releaseType = value; } }
        public DateOnly? ReleaseDate { get { return _releaseDate; } set { _releaseDate = value; } }
        public string? ImageUrl { get { return _imageUrl; } set { _imageUrl = value; } }
        public string? Genre { get { return _genre; } set { _genre = value; } }
        public IReadOnlyList<string> Songs { get { return _songs; } }
        public IReadOnlyList<Artist> MainArtists { get { return _mainArtists; } }
        public IReadOnlyList<Artist> FeaturedArtists { get { return _featuredArtists; } }

        public IReadOnlyList<ReleaseVariant> Variants { get { return _variants.AsReadOnly(); } }

        public Release(Guid releaseId, string name, ReleaseType releaseType)
        {
            _songs = new List<string>();
            _mainArtists = new List<Artist>();
            _featuredArtists = new List<Artist>();
            _releaseId = releaseId;
            _name = name;
            _releaseType = releaseType;
        }

        public Release(Guid releaseId, string name, ReleaseType releaseType, DateOnly? releaseDate, string? imageUrl, string? genre, List<string> songs, List<Artist> mainArtists, List<Artist> featuredArtists)
        {
            _releaseId = releaseId;
            _name = name;
            _releaseType = releaseType;
            _releaseDate = releaseDate;
            _imageUrl = imageUrl;
            _songs = new List<string>();
            _mainArtists = new List<Artist>();
            _featuredArtists = new List<Artist>();
            _genre = genre;
            _songs = songs;
            _mainArtists = mainArtists;
            _featuredArtists = featuredArtists;
        }

        public void AddSong(string song)
        {
            if (!_songs.Contains(song))
            {
                _songs.Add(song);
            }
            else
            {
                throw new Exception("Song already exists in release");
            }
        }

        public void RemoveSong(string song)
        {
            _songs.Remove(song);
        }

        public void AddMainArtist(Artist artist) { 
            _mainArtists.Add(artist);
        }

        public void AddFeaturedArtist(Artist artist)
        {
            _featuredArtists.Add(artist);
        }

        public bool RemoveArtist(Artist artist)
        {
            bool isRemoved = false;

            if (_mainArtists.Contains(artist))
            {
                isRemoved = RemoveMainArtist(artist);
            }
            else if (_featuredArtists.Contains(artist))
            {
                isRemoved = _featuredArtists.Remove(artist);
            }
            else
            {
                throw new Exception("Artist not found in release");
            }

            return isRemoved;
        }

        private bool RemoveMainArtist(Artist artist)
        {
            if (_mainArtists.Count > 1)
            {
                return _mainArtists.Remove(artist);
            }
            else
            {
                throw new Exception("Release must have at least one main artist");
            }
        }
    }
}
