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
        private readonly ErrorHandler _errorHandler;

        public ReleasesController(IReleaseDal releaseDal, IArtistDal artistDal, IReleaseVariantDal releaseVariantDal, IReleaseVariantImageDal rvImageDal, IUserDal userDal)
        {
            _releaseService = new ReleaseService(releaseDal, artistDal);
            _artistService = new ArtistService(artistDal);
            _releaseVariantService = new ReleaseVariantService(releaseVariantDal, releaseDal, rvImageDal);
            _notificationHandler = new NotificationHandler(this);
            _authHandler = new AuthHandler(new UserService(userDal), this);
            _errorHandler = new ErrorHandler(this);
        }

        [AllowAnonymous]
        public IActionResult Details(Guid id)
        {
            IActionResult actionResult;
            User? loggedInUser = _authHandler.GetLoggedInUser();

            if (!ModelState.IsValid)
            {
                actionResult = RedirectToAction("BadRequestError", "Error");
            }
            else
            {
                actionResult = RedirectToAction("PageNotFound", "Error");
                DataResult<Release?> getReleaseResult = _releaseService.GetById(id);

                if (getReleaseResult.Success && getReleaseResult.Data != null)
                {
                    Release release = getReleaseResult.Data;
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

                    DataResult<List<Artist>> getMainArtistsResult = _artistService.GetByRelease(release.ReleaseId, true);

                    if (getMainArtistsResult.Success)
                    {
                        List<Artist> mainArtists = getMainArtistsResult.Data!;
                        foreach (Artist artist in mainArtists)
                        {
                            releaseDetailVM.MainArtists.Add(new ArtistItemVM()
                            {
                                ArtistId = artist.ArtistId,
                                Name = artist.Name,
                                ImageUrl = artist.ImageUrl
                            });
                        }
                    }
                    else if (getMainArtistsResult.ErrorMessage != ErrorMessage.NotFound)
                    {
                        _notificationHandler.ShowErrorToast($"Unable to load main artists: {getMainArtistsResult.ErrorMessage}");
                    }

                    DataResult<List<Artist>> getFeaturedArtistsResult = _artistService.GetByRelease(release.ReleaseId, false);

                    if (getFeaturedArtistsResult.Success)
                    {
                        List<Artist> featuredArtists = getFeaturedArtistsResult.Data!;
                        foreach (Artist artist in featuredArtists)
                        {
                            releaseDetailVM.FeaturedArtists.Add(new ArtistItemVM()
                            {
                                ArtistId = artist.ArtistId,
                                Name = artist.Name,
                                ImageUrl = artist.ImageUrl
                            });
                        }
                    }
                    else if (getFeaturedArtistsResult.ErrorMessage != ErrorMessage.NotFound)
                    {
                        _notificationHandler.ShowErrorToast($"Unable to load featured artists: {getFeaturedArtistsResult.ErrorMessage}");
                    }

                    DataResult<List<ReleaseVariant>> getVariantsByReleaseResult = _releaseVariantService.GetByRelease(release);
                    if (getVariantsByReleaseResult.Success && getVariantsByReleaseResult.Data != null)
                    {
                        List<ReleaseVariant> releaseVariants = getVariantsByReleaseResult.Data;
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
                                DataResult<bool> isInCollectionResult = _releaseVariantService.CheckIfInCollection(loggedInUser, releaseVariant);
                                if (isInCollectionResult.Success)
                                {
                                    isInUserCollection = isInCollectionResult.Data;
                                }
                                else
                                {
                                    _notificationHandler.ShowErrorToast($"Unable to check if in collection: {isInCollectionResult.ErrorMessage}");
                                }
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
                    }
                    else if (getVariantsByReleaseResult.ErrorMessage != ErrorMessage.NotFound)
                    {
                        _notificationHandler.ShowErrorToast($"Unable to load release variants: {getVariantsByReleaseResult.ErrorMessage}");
                    }

                    actionResult = View(releaseDetailVM);
                }
                else
                {
                    _notificationHandler.ShowErrorToast($"Unable to load release: {getReleaseResult.ErrorMessage}");
                }
            }

            return actionResult;
        }

        [HttpGet]
        public IActionResult Create(Guid id)
        {
            IActionResult actionResult;

            if (!ModelState.IsValid)
            {
                actionResult = RedirectToAction("BadRequestError", "Error");
            }
            else
            {
                DataResult<Artist?> mainArtistResult = _artistService.GetById(id);
                if (mainArtistResult.Success && mainArtistResult.Data != null)
                {
                    ModifyReleaseVM modifyReleaseVM = new()
                    {
                        Title = "Create Release",
                        InitialArtistId = mainArtistResult.Data.ArtistId
                    };

                    actionResult = View("Modify", modifyReleaseVM);
                }
                else
                {
                    actionResult = _errorHandler.GetErrorActionResult(mainArtistResult);
                }
            }

            return actionResult;
        }

        [HttpGet]
        public IActionResult Edit(Guid id)
        {
            IActionResult actionResult;

            if (!ModelState.IsValid)
            {
                actionResult = RedirectToAction("BadRequestError", "Error");
            }
            else
            {
                DataResult<Release?> releaseResult = _releaseService.GetById(id);

                if (releaseResult.Success && releaseResult.Data != null)
                {
                    Release release = releaseResult.Data;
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
                else
                {
                    actionResult = _errorHandler.GetErrorActionResult(releaseResult);
                }
            }

            return actionResult;
        }

        [HttpPost]
        public IActionResult Save(ModifyReleaseVM model)
        {
            IActionResult actionResult = RedirectToAction("BadRequestError", "Error");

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
            IActionResult actionResult = RedirectToAction("BadRequestError", "Error");

            if (ModelState.IsValid)
            {
                DataResult<Release?> getReleaseResult = _releaseService.GetById(id);

                if (getReleaseResult.Success && getReleaseResult.Data != null)
                {
                    Result deleteResult = _releaseService.Delete(id);

                    if (deleteResult.Success)
                    {
                        _notificationHandler.ShowSuccessToast("Release deleted");
                        actionResult = RedirectToAction("Index", "Artists");
                    }
                    else
                    {
                        _notificationHandler.ShowErrorToast($"Unable to delete release: {deleteResult.ErrorMessage ?? ErrorMessage.GenericError}");
                        actionResult = RedirectToAction("Details", new { id });
                    }
                }
                else
                {
                    actionResult = _errorHandler.GetErrorActionResult(getReleaseResult);
                }
            }

            return actionResult;
        }

        [HttpGet]
        public IActionResult AddArtist(Guid id)
        {
            IActionResult actionResult = RedirectToAction("BadRequestError", "Error");

            if (ModelState.IsValid)
            {
                DataResult<Release?> releaseResult = _releaseService.GetById(id);
                if (releaseResult.Success && releaseResult.Data != null)
                {
                    DataResult<List<Artist>> existingArtistsDataResult = _artistService.GetByRelease(id, null);
                    DataResult<List<Artist>> allArtistsDataResult = _artistService.GetAll();

                    List<ArtistItemVM> existingArtistItemVMs = [];
                    List<ArtistItemVM> availableArtistItemVMs = [];

                    List<Artist> existingArtists = [];
                    List<Artist> allArtists = [];

                    if (existingArtistsDataResult.Success)
                    {
                        existingArtists = existingArtistsDataResult.Data!;
                    }
                    else
                    {
                        if (existingArtistsDataResult.ErrorMessage != "No items found")
                        {
                            _notificationHandler.ShowWarningToast($"Unable to load existing artists: {existingArtistsDataResult.ErrorMessage}");
                        }
                    }

                    if (allArtistsDataResult.Success)
                    {
                        allArtists = allArtistsDataResult.Data!;
                    }
                    else
                    {
                        _notificationHandler.ShowWarningToast($"Unable to load all artists: {allArtistsDataResult.ErrorMessage}");
                    }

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
                        ReleaseName = releaseResult.Data.Name,
                        ExistingArtists = existingArtistItemVMs,
                        AvailableArtists = availableArtistItemVMs,
                        IsMainArtist = false
                    };

                    actionResult = View(releaseArtistVM);
                }
                else
                {
                    actionResult = _errorHandler.GetErrorActionResult(releaseResult);
                }
            }

            return actionResult;
        }

        [HttpPost]
        public IActionResult AddArtist(ReleaseArtistVM model)
        {
            IActionResult actionResult = RedirectToAction("BadRequestError", "Error");

            if (ModelState.IsValid && model.ArtistId != null)
            {
                Guid artistId = (Guid)model.ArtistId;
                Result addArtistResult = _releaseService.AddArtist(model.ReleaseId, artistId, model.IsMainArtist);

                if (addArtistResult.Success)
                {
                    _notificationHandler.ShowSuccessToast("Artist added");
                    actionResult = RedirectToAction("Details", new { id = model.ReleaseId });
                }
                else
                {
                    _notificationHandler.ShowErrorToast($"Unable to add artist: {addArtistResult.ErrorMessage ?? ErrorMessage.GenericError}");
                    actionResult = View(model);
                }

            }

            return actionResult;
        }

        public IActionResult RemoveArtist(Guid id, Guid artistId)
        {
            IActionResult actionResult = RedirectToAction("BadRequestError", "Error");

            if (ModelState.IsValid)
            {
                DataResult<Release?> releaseResult = _releaseService.GetById(id);
                Artist? artistToRemove = null;

                if (releaseResult.Success && releaseResult.Data != null)
                {
                    Release release = releaseResult.Data;
                    DataResult<List<Artist>> getMainArtistsResult = _artistService.GetByRelease(release.ReleaseId, true);

                    if (getMainArtistsResult.Success)
                    {
                        List<Artist> mainArtists = getMainArtistsResult.Data!;
                        foreach (Artist artist in mainArtists)
                        {
                            release.AddMainArtist(artist);

                            if (artist.ArtistId == artistId)
                            {
                                artistToRemove = artist;
                            }
                        }
                    }
                    else
                    {
                        _notificationHandler.ShowErrorToast($"Unable to load main artists: {getMainArtistsResult.ErrorMessage}");
                    }

                    DataResult<List<Artist>> getFeaturedArtistsResult = _artistService.GetByRelease(release.ReleaseId, false);

                    if (getFeaturedArtistsResult.Success)
                    {
                        List<Artist> featuredArtists = getFeaturedArtistsResult.Data!;
                        foreach (Artist artist in featuredArtists)
                        {
                            release.AddFeaturedArtist(artist);

                            if (artist.ArtistId == artistId)
                            {
                                artistToRemove = artist;
                            }
                        }
                    }
                    else
                    {
                        if (getFeaturedArtistsResult.ErrorMessage != "No items found")
                        {
                            _notificationHandler.ShowErrorToast($"Unable to load featured artists: {getFeaturedArtistsResult.ErrorMessage}");
                        }
                    }

                    if (artistToRemove != null)
                    {
                        _releaseService.RemoveArtist(release, artistToRemove);
                        _notificationHandler.ShowSuccessToast("Artist removed");
                        actionResult = RedirectToAction("Details", new { id = id });
                    }
                }
            }

            return actionResult;
        }
    }
}
