using Microsoft.AspNetCore.Mvc;
using RecordBox_Application.Interfaces;
using RecordBox_Application.Services;
using RecordBox_WebApp.ViewModels.Artist;
using RecordBox_WebApp.ViewModels.Release;
using RecordBox_Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using RecordBox_WebApp.Handlers;
using RecordBox_Application.Utilities;
using RecordBox_Domain.Enums;

namespace RecordBox_WebApp.Controllers
{
    [Authorize(Roles = $"{nameof(Role.Moderator)},{nameof(Role.Admin)}")]
    public class ArtistsController : Controller
    {
        private readonly ArtistService _artistService;
        private readonly ReleaseService _releaseService;
        private readonly NotificationHandler _notificationHandler;
        private readonly AuthHandler _authHandler;
        private readonly ErrorHandler _errorHandler;

        public ArtistsController(IArtistDal artistDal, IReleaseDal releaseDal, IUserDal userDal)
        {
            _artistService = new ArtistService(artistDal);
            _releaseService = new ReleaseService(releaseDal, artistDal);
            _notificationHandler = new NotificationHandler(this);
            _authHandler = new AuthHandler(new UserService(userDal), this);
            _errorHandler = new ErrorHandler(this);
        }

        [AllowAnonymous]
        public IActionResult Index()
        {
            ArtistOverviewVM artistOverviewVM = new()
            {
                LoggedInUser = _authHandler.GetLoggedInUserVM()
            };

            DataResult<List<Artist>> getAllArtistsResult = _artistService.GetAll();
            if (getAllArtistsResult.Success)
            {
                List<Artist> artists = getAllArtistsResult.Data!;
                foreach (Artist artist in artists)
                {
                    artistOverviewVM.Artists.Add(new ArtistItemVM()
                    {
                        ArtistId = artist.ArtistId,
                        Name = artist.Name,
                        ImageUrl = artist.ImageUrl
                    });
                }
            }
            else
            {
                if (getAllArtistsResult.ErrorMessage != ErrorMessage.NotFound)
                {
                    _notificationHandler.ShowErrorToast($"Unable to load artists: {getAllArtistsResult.ErrorMessage}");
                }
            }

            return View(artistOverviewVM);
        }

        [AllowAnonymous]
        public IActionResult Details(Guid id)
        {
            IActionResult actionResult = RedirectToAction("BadRequestError", "Error");

            if (ModelState.IsValid)
            {
                DataResult<Artist?> artistResult = _artistService.GetById(id);

                if (artistResult.Success && artistResult.Data != null)
                {
                    Artist artist = artistResult.Data;
                    ArtistDetailVM artistDetailVM = new()
                    {
                        ArtistId = artist.ArtistId,
                        Name = artist.Name,
                        Description = artist.Description,
                        ImageUrl = artist.ImageUrl,
                        LoggedInUser = _authHandler.GetLoggedInUserVM()
                    };

                    DataResult<List<Release>> releasesResult = _releaseService.GetByArtist(artist.ArtistId, true);
                    if (releasesResult.Success && releasesResult.Data != null)
                    {
                        foreach (Release release in releasesResult.Data)
                        {
                            artistDetailVM.Releases.Add(new ReleaseItemVM()
                            {
                                ReleaseId = release.ReleaseId,
                                Name = release.Name,
                                ReleaseType = release.ReleaseType,
                                ImageUrl = release.ImageUrl,
                                ReleaseDate = release.ReleaseDate
                            });
                        }
                    }
                    else if (!releasesResult.Success && releasesResult.ErrorMessage != "No items found")
                    {
                        _notificationHandler.ShowWarningToast($"No releases found for artist: {releasesResult.ErrorMessage ?? "Something went wrong"}");
                    }

                    DataResult<List<Release>> appearancesResult = _releaseService.GetByArtist(artist.ArtistId, false);
                    if (appearancesResult.Success && appearancesResult.Data != null)
                    {
                        foreach (Release appearance in appearancesResult.Data)
                        {
                            artistDetailVM.Appearances.Add(new ReleaseItemVM()
                            {
                                ReleaseId = appearance.ReleaseId,
                                Name = appearance.Name,
                                ReleaseType = appearance.ReleaseType,
                                ImageUrl = appearance.ImageUrl,
                                ReleaseDate = appearance.ReleaseDate
                            });
                        }
                    }
                    else if (!releasesResult.Success && releasesResult.ErrorMessage != "No items found")
                    {
                        _notificationHandler.ShowWarningToast($"No appearances found for artist: {appearancesResult.ErrorMessage ?? "Something went wrong"}");
                    }

                    actionResult = View(artistDetailVM);
                }
                else
                {
                    actionResult = _errorHandler.GetErrorActionResult(artistResult);
                }
            }

            return actionResult;
        }

        [HttpGet]
        public IActionResult Create()
        {
            ModifyArtistVM modifyArtistVM = new()
            {
                Title = "Create new Artist"
            };

            return View("Modify", modifyArtistVM);
        }

        [HttpGet]
        public IActionResult Edit(Guid id)
        {
            IActionResult actionResult = RedirectToAction("BadRequestError", "Error");
            if (ModelState.IsValid)
            {
                DataResult<Artist?> artistResult = _artistService.GetById(id);

                if (artistResult.Success && artistResult.Data != null)
                {
                    Artist artist = artistResult.Data;
                    ModifyArtistVM modifyArtistVM = new()
                    {
                        Title = "Modify Artist",
                        ArtistId = artist.ArtistId,
                        Name = artist.Name,
                        Description = artist.Description,
                        ImageUrl = artist.ImageUrl
                    };

                    actionResult = View("Modify", modifyArtistVM);
                }
                else
                {
                    actionResult = _errorHandler.GetErrorActionResult(artistResult);
                }
            }

            return actionResult;
        }

        [HttpPost]
        public IActionResult Save(ModifyArtistVM model)
        {
            IActionResult actionResult = BadRequest();

            if (ModelState.IsValid)
            {
                if (model.ArtistId != null)
                {
                    Artist artist = new(model.ArtistId.Value, model.Name!, model.Description, model.ImageUrl);
                    Result updateResult = _artistService.Update(artist);

                    if (updateResult.Success)
                    {
                        _notificationHandler.ShowSuccessToast("Artist updated");
                        actionResult = RedirectToAction("Details", new { id = artist.ArtistId });
                    }
                    else
                    {
                        _notificationHandler.ShowErrorToast($"Unable to update artist: {updateResult.ErrorMessage}");
                    }
                }
                else
                {
                    Artist artist = new(Guid.NewGuid(), model.Name!, model.Description, model.ImageUrl);
                    Result createResult = _artistService.Create(artist);
                    if (createResult.Success)
                    {
                        _notificationHandler.ShowSuccessToast("Artist created");
                        actionResult = RedirectToAction("Details", new { id = artist.ArtistId });
                    }
                    else
                    {
                        _notificationHandler.ShowErrorToast($"Unable to create artist: {createResult.ErrorMessage}");
                    }
                }
            }

            return actionResult;
        }

        public IActionResult Delete(Guid id)
        {
            IActionResult actionResult = RedirectToAction("BadRequestError", "Error");
            if (ModelState.IsValid)
            {
                DataResult<Artist?> getByIdResult = _artistService.GetById(id);

                if (getByIdResult.Success && getByIdResult.Data != null)
                {
                    Artist? artist = getByIdResult.Data;
                    DataResult<List<Release>> releasesResult = _releaseService.GetByArtist(artist.ArtistId, true);
                    if (releasesResult.Success && releasesResult.Data != null)
                    {
                        foreach (Release release in releasesResult.Data)
                        {
                            artist.AddReleaseAsMainArtist(release);
                        }
                    }

                    DataResult<List<Release>> appearancesResult = _releaseService.GetByArtist(artist.ArtistId, false);
                    if (appearancesResult.Success && appearancesResult.Data != null)
                    {
                        foreach (Release appearance in appearancesResult.Data)
                        {
                            artist.AddReleaseAsFeaturedArtist(appearance);
                        }
                    }

                    Result deleteResult = _artistService.Delete(artist);

                    if (deleteResult.Success)
                    {
                        _notificationHandler.ShowSuccessToast("Artist deleted");
                        actionResult = RedirectToAction("Index");
                    }
                    else
                    {
                        _notificationHandler.ShowErrorToast($"Unable to delete artist: {deleteResult.ErrorMessage}");
                        actionResult = RedirectToAction("Details", new { id = artist.ArtistId });
                    }
                } else
                {
                    actionResult = _errorHandler.GetErrorActionResult(getByIdResult);
                }
            }

            return actionResult;
        }
    }
}
