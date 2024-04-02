using Microsoft.AspNetCore.Mvc;
using RecordBox_Application.DataTransferObjects.Artist;
using RecordBox_Application.DataTransferObjects.Release;
using RecordBox_Application.Interfaces;
using RecordBox_Application.Services;
using RecordBox_Application.ViewModels.Artist;
using RecordBox_Application.ViewModels.Release;
using RecordBox_Domain;

namespace RecordBox_WebApp.Controllers
{
    public class ReleasesController : Controller
    {
        private readonly ReleaseService _releaseService;
        private readonly ArtistService _artistService;

        public ReleasesController(IReleaseDal releaseDal, IArtistDal artistDal)
        {
            _releaseService = new ReleaseService(releaseDal);
            _artistService = new ArtistService(artistDal);
        }

        public IActionResult Details(Guid id)
        {
            IActionResult actionResult = NotFound();

            Release? release = _releaseService.GetById(id);

            if (release != null)
            {
                ReleaseDetailVM releaseDetailVM = new ReleaseDetailVM(release.ReleaseId, release.Name, release.ReleaseType)
                {
                    ReleaseDate = release.ReleaseDate,
                    Genre = release.Genre,
                    ImageUrl = release.ImageUrl,
                    Songs = release.Songs
                };

                List<Artist> mainArtists = _artistService.GetByRelease(release.ReleaseId, true);
                foreach (Artist artist in mainArtists)
                {
                    releaseDetailVM.MainArtists.Add(new ArtistItemVM(artist.ArtistId, artist.Name, artist.ImageUrl));
                }

                List<Artist> featuredArtists = _artistService.GetByRelease(release.ReleaseId, false);
                foreach (Artist artist in featuredArtists)
                {
                    releaseDetailVM.FeaturedArtists.Add(new ArtistItemVM(artist.ArtistId, artist.Name, artist.ImageUrl));
                }

                actionResult = View(releaseDetailVM);
            }

            return actionResult;
        }

        [HttpGet]
        public IActionResult Create(Guid id)
        {
            IActionResult actionResult = NotFound();
            ModifyReleaseVM modifyReleaseVM = new ModifyReleaseVM();

            Artist? mainArtist = _artistService.GetById(id);
            if (mainArtist != null)
            {
                modifyReleaseVM.InitialArtistId = mainArtist.ArtistId;

                actionResult = View("Modify", modifyReleaseVM);
            }

            return actionResult;
        }

        [HttpGet]
        public IActionResult Edit(Guid id)
        {
            IActionResult actionResult = NotFound();
            ModifyReleaseVM modifyReleaseVM = new ModifyReleaseVM();

            Release? release = _releaseService.GetById(id);
            if (release != null)
            {
                modifyReleaseVM.ReleaseId = release.ReleaseId;
                modifyReleaseVM.Name = release.Name;
                modifyReleaseVM.ReleaseType = release.ReleaseType;
                modifyReleaseVM.ReleaseDate = release.ReleaseDate;
                modifyReleaseVM.Genre = release.Genre;
                modifyReleaseVM.ImageUrl = release.ImageUrl;
                modifyReleaseVM.Songs = string.Join("\n", release.Songs);

                actionResult = View("Modify", modifyReleaseVM);
            }

            return actionResult;
        }

        [HttpPost]
        public IActionResult Save(ModifyReleaseVM model)
        {
            IActionResult actionResult = BadRequest();
            if (ModelState.IsValid)
            {
                List<string> songs = new();
                if (!string.IsNullOrEmpty(model.Songs))
                {
                    songs = model.Songs.Split(',').ToList();
                }

                if (model.ReleaseId != null)
                {
                    Guid releaseId = (Guid)model.ReleaseId;
                    Release release = new Release(releaseId, model.Name!, model.ReleaseType)
                    {
                        ReleaseDate = model.ReleaseDate,
                        Genre = model.Genre,
                        ImageUrl = model.ImageUrl
                    };

                    foreach (string song in songs)
                    {
                        release.AddSong(song);
                    }

                    _releaseService.Update(release);

                    actionResult = RedirectToAction("Details", new { id = releaseId });
                }
                else if (model.InitialArtistId != null)
                {
                    Guid releaseId = Guid.NewGuid();
                    Guid artistId = (Guid)model.InitialArtistId;

                    Release release = new Release(releaseId, model.Name!, model.ReleaseType)
                    {
                        ReleaseDate = model.ReleaseDate,
                        Genre = model.Genre,
                        ImageUrl = model.ImageUrl
                    };

                    foreach (string song in songs)
                    {
                        release.AddSong(song);
                    }

                    _releaseService.Create(release, artistId);

                    actionResult = RedirectToAction("Details", new { id = releaseId });
                }
            }

            return actionResult;
        }

        public IActionResult Delete(Guid id)
        {
            _releaseService.Delete(id);
            return RedirectToAction("Index", "Artists");
        }

        [HttpGet]
        public IActionResult AddArtist(Guid id)
        {
            IActionResult actionResult = NotFound();

            Release? release = _releaseService.GetById(id);
            if (release != null)
            {
                List<Artist> existingArtists = _artistService.GetByRelease(id, null);
                List<Artist> allArtists = _artistService.GetAll();

                List<ArtistItemVM> existingArtistItemVMs = new List<ArtistItemVM>();
                List<ArtistItemVM> availableArtistItemVMs = new List<ArtistItemVM>();

                foreach (Artist artist in allArtists)
                {
                    if (existingArtists.Exists(a => a.ArtistId == artist.ArtistId))
                    {
                        existingArtistItemVMs.Add(new ArtistItemVM(artist.ArtistId, artist.Name, artist.ImageUrl));
                    }
                    else
                    {
                        availableArtistItemVMs.Add(new ArtistItemVM(artist.ArtistId, artist.Name, artist.ImageUrl));
                    }
                }

                ReleaseArtistVM releaseArtistVM = new ReleaseArtistVM()
                {
                    ReleaseId = id,
                    ReleaseName = release.Name,
                    ExistingArtists = existingArtistItemVMs,
                    AvailableArtists = availableArtistItemVMs,
                    IsMainArtist = false
                };

                actionResult = View(releaseArtistVM);
            }

            return actionResult;
        }

        [HttpPost]
        public IActionResult AddArtist(ReleaseArtistVM model)
        {
            IActionResult actionResult = BadRequest();
            if (ModelState.IsValid)
            {
                if (model.ArtistId != null)
                {
                    Guid artistId = (Guid)model.ArtistId;
                    _releaseService.AddArtist(model.ReleaseId, artistId, model.IsMainArtist);

                    actionResult = RedirectToAction("Details", new { id = model.ReleaseId });
                }
            }

            return actionResult;
        }

        public IActionResult RemoveArtist(Guid id, Guid artistId)
        {
            IActionResult actionResult = BadRequest();

            Release? release = _releaseService.GetById(id);
            Artist? artistToRemove = null;

            if (release != null)
            {
                List<Artist> mainArtists = _artistService.GetByRelease(release.ReleaseId, true);
                foreach (Artist artist in mainArtists)
                {
                    release.AddMainArtist(artist);

                    if (artist.ArtistId == artistId)
                    {
                        artistToRemove = artist;
                    }
                }

                List<Artist> featuredArtists = _artistService.GetByRelease(release.ReleaseId, false);
                foreach (Artist artist in featuredArtists)
                {
                    release.AddFeaturedArtist(artist);

                    if (artist.ArtistId == artistId)
                    {
                        artistToRemove = artist;
                    }
                }

                if (artistToRemove != null)
                {
                    _releaseService.RemoveArtist(release, artistToRemove);
                    actionResult = RedirectToAction("Details", new { id = id });
                }
            }

            return actionResult;
        }
    }
}
