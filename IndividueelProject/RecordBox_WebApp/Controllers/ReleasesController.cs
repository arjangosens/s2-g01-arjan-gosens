using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecordBox_Application.Interfaces;
using RecordBox_Application.Services;
using RecordBox_Domain.Entities;
using RecordBox_Domain.Enums;
using RecordBox_WebApp.Filters;
using RecordBox_WebApp.Handlers;
using RecordBox_WebApp.ViewModels;
using RecordBox_WebApp.ViewModels.Artist;
using RecordBox_WebApp.ViewModels.Release;
using RecordBox_WebApp.ViewModels.ReleaseVariant;

namespace RecordBox_WebApp.Controllers
{
    [Authorize(Roles = $"{nameof(Role.Moderator)},{nameof(Role.Admin)}")]
    public class ReleasesController : Controller
    {
        private readonly ReleaseService _releaseService;
        private readonly ArtistService _artistService;
        private readonly NotificationHandler _notificationHandler;
        private readonly AuthHandler _authHandler;
        private readonly ErrorHandler _errorHandler;
        private readonly ArtistHandler _artistHandler;
        private readonly ReleaseVariantHandler _releaseVariantHandler;

        public ReleasesController(IReleaseDal releaseDal, IArtistDal artistDal, IReleaseVariantDal releaseVariantDal, IReleaseVariantImageDal rvImageDal, IUserDal userDal)
        {
            _releaseService = new ReleaseService(releaseDal, artistDal);
            _artistService = new ArtistService(artistDal);
            _notificationHandler = new NotificationHandler(this);
            _authHandler = new AuthHandler(new UserService(userDal), this);
            _errorHandler = new ErrorHandler(this);
            _artistHandler = new ArtistHandler(_artistService);
            _releaseVariantHandler = new ReleaseVariantHandler(new ReleaseVariantService(releaseVariantDal, releaseDal, rvImageDal));

        }

        [ValidateModelState]
        [AllowAnonymous]
        public IActionResult Index(ReleaseFilterVM releaseFilter, int? page)
        {
            Pagination pagination = new(0, 18);

            ReleaseFilter releaseFilterObj = new()
            {
                Name = releaseFilter.Name,
                ReleaseType = releaseFilter.ReleaseType,
                Genre = releaseFilter.Genre,
                ArtistId = releaseFilter.ArtistId,
                SortField = releaseFilter.SortField,
                SortOrderAsc = releaseFilter.SortOrderAsc
            };

            DataResult<Pagination> paginationInfoResult = _releaseService.GetAllPaginationInfo(
                releaseFilter: releaseFilterObj,
                itemsPerPage: pagination.ItemsPerPage
                );

            if (paginationInfoResult.IsSuccessWithData())
            {
                pagination = paginationInfoResult.Data!;
            }

            DataResult<List<Release>> getAllReleasesResult = _releaseService.GetAll(releaseFilterObj, itemsPerPage: pagination.ItemsPerPage, pageNumber: page ?? 1);
            List<ReleaseItemVM> releases = [];
            List<ArtistItemVM> allArtists = [];

            if (getAllReleasesResult.IsSuccessWithData())
            {
                DataResult<List<ArtistItemVM>> allArtistsResult = _artistHandler.GetAllArtistVMs();

                if (allArtistsResult.IsSuccessWithData())
                {
                    allArtists = allArtistsResult.Data!;
                }
                else if (allArtistsResult.ErrorMessage != ErrorMessage.NotFound)
                {
                    _notificationHandler.ShowErrorToast($"Unable to load artists: {allArtistsResult.ErrorMessage}");
                }

                foreach (Release release in getAllReleasesResult.Data!)
                {
                    List<ArtistItemVM> mainArtists = [];
                    DataResult<List<ArtistItemVM>> mainArtistsResult = _artistHandler.GetReleaseArtistVMs(release.ReleaseId, true);

                    if (mainArtistsResult.Success && mainArtistsResult.Data != null)
                    {
                        mainArtists = mainArtistsResult.Data;
                    }
                    else
                    {
                        _notificationHandler.ShowErrorToast($"Unable to load main artists: {mainArtistsResult.ErrorMessage}");
                    }

                    releases.Add(new ReleaseItemVM()
                    {
                        ReleaseId = release.ReleaseId,
                        Name = release.Name,
                        ReleaseType = release.ReleaseType,
                        ReleaseDate = release.ReleaseDate,
                        Genre = release.Genre,
                        ImageUrl = release.ImageUrl,
                        MainArtists = mainArtists,
                    });
                }
            }
            else if (getAllReleasesResult.ErrorMessage != ErrorMessage.NotFound)
            {
                _notificationHandler.ShowErrorToast($"Unable to load releases: {getAllReleasesResult.ErrorMessage}");
            }

            PaginationVM paginationVM = new()
            {
                Page = page ?? 1,
                PageSize = pagination.ItemsPerPage,
                TotalPages = pagination.TotalPages,
                TotalItems = pagination.TotalItems
            };

            releaseFilter.Pagination = paginationVM;

            ReleaseIndexVM releaseIndexVM = new()
            {
                Releases = releases,
                Artists = allArtists,
                Filter = releaseFilter
            };

            return View(releaseIndexVM);
        }

        [ValidateModelState]
        [AllowAnonymous]
        public IActionResult Details(Guid id)
        {
            IActionResult actionResult;
            User? loggedInUser = _authHandler.GetLoggedInUser();
            DataResult<Release?> getReleaseResult = _releaseService.GetById(id);

            if (getReleaseResult.IsSuccessWithData())
            {
                Release release = getReleaseResult.Data!;
                List<ArtistItemVM> mainArtists = [];
                DataResult<List<ArtistItemVM>> getMainArtistsResult = _artistHandler.GetReleaseArtistVMs(release.ReleaseId, true);

                if (getMainArtistsResult.IsSuccessWithData())
                {
                    mainArtists = getMainArtistsResult.Data!;
                }
                else if (getMainArtistsResult.ErrorMessage != ErrorMessage.NotFound)
                {
                    _notificationHandler.ShowErrorToast($"Unable to load main artists: {getMainArtistsResult.ErrorMessage}");
                }

                List<ArtistItemVM> featuredArtists = [];
                DataResult<List<ArtistItemVM>> getFeaturedArtistsResult = _artistHandler.GetReleaseArtistVMs(release.ReleaseId, false);

                if (getFeaturedArtistsResult.IsSuccessWithData())
                {
                    featuredArtists = getFeaturedArtistsResult.Data!;
                }
                else if (getFeaturedArtistsResult.ErrorMessage != ErrorMessage.NotFound)
                {
                    _notificationHandler.ShowErrorToast($"Unable to load featured artists: {getFeaturedArtistsResult.ErrorMessage}");
                }

                List<ReleaseVariantItemVM> variants = [];
                DataResult<List<ReleaseVariantItemVM>> getVariantsResult = _releaseVariantHandler.GetVariantVMsOfRelease(release, loggedInUser);

                if (getVariantsResult.IsSuccessWithData())
                {
                    variants = getVariantsResult.Data!;
                }
                else if (getVariantsResult.ErrorMessage != ErrorMessage.NotFound)
                {
                    _notificationHandler.ShowErrorToast($"Unable to load release variants: {getVariantsResult.ErrorMessage}");
                }

                ReleaseDetailVM releaseDetailVM = new()
                {
                    ReleaseId = release.ReleaseId,
                    Name = release.Name,
                    ReleaseType = release.ReleaseType,
                    ReleaseDate = release.ReleaseDate,
                    Genre = release.Genre,
                    ImageUrl = release.ImageUrl,
                    Songs = release.Songs.ToList(),
                    MainArtists = mainArtists,
                    FeaturedArtists = featuredArtists,
                    LoggedInUser = _authHandler.GetLoggedInUserVM(),
                    Variants = variants
                };

                actionResult = View(releaseDetailVM);
            }
            else
            {
                actionResult = _errorHandler.GetErrorActionResult(getReleaseResult);
            }

            return actionResult;
        }

        [ValidateModelState]
        [HttpGet]
        public IActionResult Create(Guid id)
        {
            IActionResult actionResult;
            DataResult<Artist?> mainArtistResult = _artistService.GetById(id);
            if (mainArtistResult.IsSuccessWithData())
            {
                ModifyReleaseVM modifyReleaseVM = new()
                {
                    Title = "Create Release",
                    InitialArtistId = mainArtistResult.Data!.ArtistId
                };

                actionResult = View("Modify", modifyReleaseVM);
            }
            else
            {
                actionResult = _errorHandler.GetErrorActionResult(mainArtistResult);
            }

            return actionResult;
        }

        [ValidateModelState]
        [HttpGet]
        public IActionResult Edit(Guid id)
        {
            IActionResult actionResult;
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


            return actionResult;
        }

        [HttpPost]
        public IActionResult Save(ModifyReleaseVM model)
        {
            IActionResult actionResult;
            List<string> songs = new();
            if (!string.IsNullOrEmpty(model.Songs))
            {
                songs = model.Songs.Split(',').ToList();
            }

            if (!ModelState.IsValid)
            {
                actionResult = View("Modify", model);
            }
            else if (model.ReleaseId != null)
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

                Result result = _releaseService.Update(release);

                if (result.Success)
                {
                    _notificationHandler.ShowSuccessToast("Release updated");
                    actionResult = RedirectToAction("Details", new { id = releaseId });
                }
                else
                {
                    actionResult = _errorHandler.GetErrorActionResult(result);
                }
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

                Result result = _releaseService.Create(release, artistId);
                if (result.Success)
                {
                    _notificationHandler.ShowSuccessToast("Release created");
                    actionResult = RedirectToAction("Details", new { id = releaseId });
                }
                else
                {
                    actionResult = _errorHandler.GetErrorActionResult(result);
                }
            }
            else
            {
                actionResult = _errorHandler.GetErrorActionResult(Result.FailureResult("No initial artist was given"));
            }

            return actionResult;
        }

        [ValidateModelState]
        public IActionResult Delete(Guid id)
        {
            IActionResult actionResult;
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


            return actionResult;
        }

        [ValidateModelState]
        [HttpGet]
        public IActionResult AddArtist(Guid id)
        {
            IActionResult actionResult;
            DataResult<Release?> releaseResult = _releaseService.GetById(id);
            if (releaseResult.Success && releaseResult.Data != null)
            {
                DataResult<List<ArtistItemVM>> existingArtistsDataResult = _artistHandler.GetReleaseArtistVMs(id, null);
                DataResult<List<Artist>> allArtistsDataResult = _artistService.GetAll();
                List<ArtistItemVM> existingArtistItemVMs = [];
                List<ArtistItemVM> availableArtistItemVMs = [];
                List<Artist> allArtists = [];

                if (existingArtistsDataResult.IsSuccessWithData())
                {
                    existingArtistItemVMs = existingArtistsDataResult.Data!;
                }
                else if (existingArtistsDataResult.ErrorMessage != ErrorMessage.NotFound)
                {
                    _notificationHandler.ShowWarningToast($"Unable to load existing artists: {existingArtistsDataResult.ErrorMessage}");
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
                    if (!existingArtistItemVMs.Exists(a => a.ArtistId == artist.ArtistId))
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

        [ValidateModelState]
        public IActionResult RemoveArtist(Guid id, Guid artistId)
        {
            IActionResult actionResult = RedirectToAction("Details", new { id = id });
            DataResult<Release?> releaseResult = _releaseService.GetById(id);
            Artist? artistToRemove = null;

            if (releaseResult.IsSuccessWithData())
            {
                Release release = releaseResult.Data!;
                DataResult<List<Artist>> getMainArtistsResult = _artistService.GetByRelease(release.ReleaseId, true);

                if (getMainArtistsResult.Success)
                {
                    release = AddArtistsToRelease(release, true, getMainArtistsResult.Data!, artistId, out artistToRemove);
                }
                else
                {
                    _notificationHandler.ShowErrorToast($"Unable to load main artists: {getMainArtistsResult.ErrorMessage}");
                }

                DataResult<List<Artist>> getFeaturedArtistsResult = _artistService.GetByRelease(release.ReleaseId, false);
                if (getFeaturedArtistsResult.Success)
                {
                    release = AddArtistsToRelease(release, false, getFeaturedArtistsResult.Data!, artistId, out Artist? featuredArtistToRemove);

                    if (featuredArtistToRemove != null)
                    {
                        artistToRemove = featuredArtistToRemove;
                    }
                }
                else if (getFeaturedArtistsResult.ErrorMessage != ErrorMessage.NotFound)
                {
                    _notificationHandler.ShowErrorToast($"Unable to load featured artists: {getFeaturedArtistsResult.ErrorMessage ?? ErrorMessage.GenericError}");

                }

                if (artistToRemove != null)
                {
                    _releaseService.RemoveArtist(release, artistToRemove);
                    _notificationHandler.ShowSuccessToast("Artist removed");
                }
            }
            else
            {
                actionResult = _errorHandler.GetErrorActionResult(releaseResult);
            }

            return actionResult;
        }

        private static Release AddArtistsToRelease(Release release, bool isMainArtist, List<Artist> artists, Guid artistToRemoveId, out Artist? artistToRemove)
        {
            artistToRemove = null;

            foreach (Artist artist in artists)
            {
                if (isMainArtist)
                {
                    release.AddMainArtist(artist);
                }
                else
                {
                    release.AddFeaturedArtist(artist);
                }

                if (artist.ArtistId == artistToRemoveId)
                {
                    artistToRemove = artist;
                }
            }

            return release;
        }
    }
}