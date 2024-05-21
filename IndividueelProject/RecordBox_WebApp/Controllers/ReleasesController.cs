using Microsoft.AspNetCore.Mvc;
using RecordBox_Application.Interfaces;
using RecordBox_Application.Services;
using RecordBox_WebApp.ViewModels.Artist;
using RecordBox_WebApp.ViewModels.Release;
using RecordBox_WebApp.ViewModels.ReleaseVariant;
using RecordBox_Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using RecordBox_WebApp.Handlers;
using RecordBox_Domain.Enums;

namespace RecordBox_WebApp.Controllers
{
    [Authorize(Roles = $"{nameof(Role.Moderator)},{nameof(Role.Admin)}")]
    public class ReleasesController : Controller
    {
        private readonly ReleaseService _releaseService;
        private readonly ArtistService _artistService;
        private readonly ReleaseVariantService _releaseVariantService;
        private readonly NotificationHandler _notificationHandler;
        private readonly AuthHandler _authHandler;
        

        public ReleasesController(IReleaseDal releaseDal, IArtistDal artistDal, IReleaseVariantDal releaseVariantDal, IReleaseVariantImageDal rvImageDal, IUserDal userDal)
        {
            _releaseService = new ReleaseService(releaseDal, artistDal);
            _artistService = new ArtistService(artistDal);
            _releaseVariantService = new ReleaseVariantService(releaseVariantDal, releaseDal, rvImageDal);
            _notificationHandler = new NotificationHandler(this);
            _authHandler = new AuthHandler(new UserService(userDal), this);
        }

        [AllowAnonymous]
        public IActionResult Details(Guid id)
        {
            IActionResult actionResult = RedirectToAction("PageNotFound", "Error");
            User? loggedInUser = _authHandler.GetLoggedInUser();
            Release? release = _releaseService.GetById(id);

            if (release != null)
            {
                ReleaseDetailVM releaseDetailVM = new()
                {
                    ReleaseId = release.ReleaseId,
                    Name = release.Name,
                    ReleaseType = release.ReleaseType,
                    ReleaseDate = release.ReleaseDate,
                    Genre = release.Genre,
                    ImageUrl = release.ImageUrl,
                    Songs = release.Songs.ToList(),
                    LoggedInUser = _authHandler.GetLoggedInUserVM()
                };

                List<Artist> mainArtists = _artistService.GetByRelease(release.ReleaseId, true);
                foreach (Artist artist in mainArtists)
                {
                    releaseDetailVM.MainArtists.Add(new ArtistItemVM()
                    {
                        ArtistId = artist.ArtistId,
                        Name = artist.Name,
                        ImageUrl = artist.ImageUrl
                    });
                }

                List<Artist> featuredArtists = _artistService.GetByRelease(release.ReleaseId, false);
                foreach (Artist artist in featuredArtists)
                {
                    releaseDetailVM.FeaturedArtists.Add(new ArtistItemVM()
                    {
                        ArtistId = artist.ArtistId,
                        Name = artist.Name,
                        ImageUrl = artist.ImageUrl
                    });
                }

                List<ReleaseVariant> releaseVariants = _releaseVariantService.GetByRelease(release);
                foreach (ReleaseVariant releaseVariant in releaseVariants)
                {
                    Guid? thumbnailId = null;
                    bool isInUserCollection = false;
                    if (releaseVariant.Images.Count > 0)
                    {
                        thumbnailId = releaseVariant.Images[0].RvImageId;
                    }

                    if (loggedInUser != null)
                    {
                        isInUserCollection = _releaseVariantService.CheckIfInCollection(loggedInUser, releaseVariant);
                    }

                    releaseDetailVM.Variants.Add(new ReleaseVariantItemVM()
                    {
                        ReleaseVariantId = releaseVariant.ReleaseVariantId,
                        Format = releaseVariant.Format,
                        ReleaseDate = releaseVariant.ReleaseDate,
                        Location = releaseVariant.Location,
                        ThumbnailId = thumbnailId,
                        IsInUserCollection = isInUserCollection
                    });
                }

                actionResult = View(releaseDetailVM);
            }

            return actionResult;
        }

        [HttpGet]
        public IActionResult Create(Guid id)
        {
            IActionResult actionResult = RedirectToAction("PageNotFound", "Error");

            Artist? mainArtist = _artistService.GetById(id);
            if (mainArtist != null)
            {
                ModifyReleaseVM modifyReleaseVM = new()
                {
                    Title = "Create Release",
                    InitialArtistId = mainArtist.ArtistId
                };

                actionResult = View("Modify", modifyReleaseVM);
            }

            return actionResult;
        }

        [HttpGet]
        public IActionResult Edit(Guid id)
        {
            IActionResult actionResult = RedirectToAction("PageNotFound", "Error");
            Release? release = _releaseService.GetById(id);

            if (release != null)
            {
                ModifyReleaseVM modifyReleaseVM = new()
                {
                    Title = "Modify Release",
                    ReleaseId = release.ReleaseId,
                    Name = release.Name,
                    ReleaseType = release.ReleaseType,
                    ReleaseDate = release.ReleaseDate,
                    Genre = release.Genre,
                    ImageUrl = release.ImageUrl,
                    Songs = string.Join("\n", release.Songs)
                };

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
                    _notificationHandler.ShowSuccessToast("Release updated");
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
                    _notificationHandler.ShowSuccessToast("Release created");
                    actionResult = RedirectToAction("Details", new { id = releaseId });
                }
            }

            return actionResult;
        }

        public IActionResult Delete(Guid id)
        {
            _releaseService.Delete(id);
            _notificationHandler.ShowSuccessToast("Release deleted");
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

                List<ArtistItemVM> existingArtistItemVMs = [];
                List<ArtistItemVM> availableArtistItemVMs = [];

                foreach (Artist artist in allArtists)
                {
                    if (existingArtists.Exists(a => a.ArtistId == artist.ArtistId))
                    {
                        existingArtistItemVMs.Add(new ArtistItemVM()
                        {
                            ArtistId = artist.ArtistId,
                            Name = artist.Name,
                            ImageUrl = artist.ImageUrl
                        });
                    }
                    else
                    {
                        availableArtistItemVMs.Add(new ArtistItemVM()
                        {
                            ArtistId = artist.ArtistId,
                            Name = artist.Name,
                            ImageUrl = artist.ImageUrl
                        });
                    }
                }

                ReleaseArtistVM releaseArtistVM = new()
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

            if (ModelState.IsValid && model.ArtistId != null)
            {
                Guid artistId = (Guid)model.ArtistId;
                _releaseService.AddArtist(model.ReleaseId, artistId, model.IsMainArtist);
                _notificationHandler.ShowSuccessToast("Artist added");
                actionResult = RedirectToAction("Details", new { id = model.ReleaseId });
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
                    _notificationHandler.ShowSuccessToast("Artist removed");
                    actionResult = RedirectToAction("Details", new { id = id });
                }
            }

            return actionResult;
        }
    }
}
