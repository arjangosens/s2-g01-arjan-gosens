using RecordBox_Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Domain.Entities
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

        public Result AddSong(string song)
        {
            Result result;
            if (!_songs.Contains(song))
            {
                _songs.Add(song);
                result = Result.SuccessResult();
            }
            else
            {
                result = Result.FailureResult("Song already exists in release");
            }

            return result;
        }

        public Result RemoveSong(string song)
        {
            Result result = Result.SuccessResult();
            if (!_songs.Remove(song))
            {
                result = Result.FailureResult("Song not found in release");
            }

            return result;
        }

        public Result AddMainArtist(Artist artist)
        {
            Result result;
            if (!_mainArtists.Contains(artist) && !_featuredArtists.Contains(artist))
            {
                _mainArtists.Add(artist);
                result = Result.SuccessResult();
            }
            else
            {
                result = Result.FailureResult("Artist already exists in release");
            }

            return result;
        }

        public Result AddFeaturedArtist(Artist artist)
        {
            Result result;
            if (!_mainArtists.Contains(artist) && !_featuredArtists.Contains(artist))
            {
                _featuredArtists.Add(artist);
                result = Result.SuccessResult();
            }
            else
            {
                result = Result.FailureResult("Artist already exists in release");
            }

            return result;
        }

        public Result RemoveArtist(Artist artist)
        {
            Result result;
            if (_mainArtists.Contains(artist))
            {
                result = RemoveMainArtist(artist);
            }
            else if (_featuredArtists.Contains(artist))
            {
                result = _featuredArtists.Remove(artist) ? Result.SuccessResult() : Result.FailureResult("Artist could not be removed");
            }
            else
            {
                result = Result.FailureResult("Artist not found in release");
            }

            return result;
        }

        private Result RemoveMainArtist(Artist artist)
        {
            Result result;
            if (_mainArtists.Count > 1)
            {
                if (_mainArtists.Remove(artist))
                {
                    result = Result.SuccessResult();
                }
                else
                {
                    result = Result.FailureResult("Artist not found in release");
                }
            }
            else
            {
                result = Result.FailureResult("Release must have at least one main artist");
            }

            return result;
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
