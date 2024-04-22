using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Domain
{
    public class Release
    {
        private readonly List<string> _songs;
        private readonly List<Artist> _mainArtists;
        private readonly List<Artist> _featuredArtists;
        private readonly List<ReleaseVariant> _variants;

        public Guid ReleaseId { get; private set; }
        public string Name { get; set; }
        public ReleaseType ReleaseType { get; set; }
        public DateOnly? ReleaseDate { get; set; }
        public string? ImageUrl { get; set; }
        public string? Genre { get; set; }
        public IReadOnlyList<string> Songs { get { return _songs; } }
        public IReadOnlyList<Artist> MainArtists { get { return _mainArtists; } }
        public IReadOnlyList<Artist> FeaturedArtists { get { return _featuredArtists; } }
        public IReadOnlyList<ReleaseVariant> Variants { get { return _variants; } }

        public Release(Guid releaseId, string name, ReleaseType releaseType)
        {
            ReleaseId = releaseId;
            Name = name;
            ReleaseType = releaseType;
            _songs = [];
            _mainArtists = [];
            _featuredArtists = [];
            _variants = [];
        }

        public void AddSong(string song)
        {
            if (!_songs.Contains(song))
            {
                _songs.Add(song);
            }
            else
            {
                throw new InvalidOperationException("Song already exists in release");
            }
        }

        public void RemoveSong(string song)
        {
            if (_songs.Contains(song))
            {
                _songs.Remove(song);
            }
            else
            {
                throw new KeyNotFoundException("Song not found in release");
            }

        }

        public void AddMainArtist(Artist artist)
        {
            if (!_mainArtists.Contains(artist) && !_featuredArtists.Contains(artist))
            {
                _mainArtists.Add(artist);
            }
            else
            {
                throw new InvalidOperationException("Artist already exists in release");
            }
        }

        public void AddFeaturedArtist(Artist artist)
        {
            if (!_mainArtists.Contains(artist) && !_featuredArtists.Contains(artist))
            {
                _featuredArtists.Add(artist);
            }
            else
            {
                throw new InvalidOperationException("Artist already exists in release");
            }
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
                throw new KeyNotFoundException("Artist not found in release");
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
                throw new InvalidOperationException("Release must have at least one main artist");
            }
        }

        public override bool Equals(object? obj)
        {
            return obj is Release release &&
                   ReleaseId.Equals(release.ReleaseId);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(ReleaseId);
        }
    }
}
