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

        public ArtistsController(IArtistDal artistDal, IReleaseDal releaseDal, IUserDal userDal)
        {
            _artistService = new ArtistService(artistDal);
            _releaseService = new ReleaseService(releaseDal, artistDal);
            _notificationHandler = new NotificationHandler(this);
            _authHandler = new AuthHandler(new UserService(userDal), this);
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
            } else
            {
                _notificationHandler.ShowErrorToast($"Unable to load artists: {getAllArtistsResult.ErrorMessage}");
            }

            return View(artistOverviewVM);
        }

        [AllowAnonymous]
        public IActionResult Details(Guid id)
        {
            IActionResult actionResult = RedirectToAction("PageNotFound", "Error");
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

                List<Release> releases = _releaseService.GetByArtist(artist.ArtistId, true);
                foreach (Release release in releases)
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

                List<Release> appearances = _releaseService.GetByArtist(artist.ArtistId, false);
                foreach (Release appearance in appearances)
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

                actionResult = View(artistDetailVM);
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
            IActionResult actionResult = RedirectToAction("PageNotFound", "Error");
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
            IActionResult actionResult = RedirectToAction("PageNotFound", "Error");
            DataResult<Artist?> getByIdResult = _artistService.GetById(id);

            if (getByIdResult.Success && getByIdResult.Data != null)
            {
                Artist? artist = getByIdResult.Data;
                List<Release> releases = _releaseService.GetByArtist(artist.ArtistId, true);
                foreach (Release release in releases)
                {
                    artist.AddReleaseAsMainArtist(release);
                }

                List<Release> appearances = _releaseService.GetByArtist(artist.ArtistId, false);
                foreach (Release appearance in appearances)
                {
                    artist.AddReleaseAsFeaturedArtist(appearance);
                }

                try
                {
                    _artistService.Delete(artist);
                    _notificationHandler.ShowSuccessToast("Artist deleted");
                    actionResult = RedirectToAction("Index");
                }
                catch (Exception e)
                {
                    _notificationHandler.ShowErrorToast($"Unable to delete artist: {e.Message}");
                    actionResult = RedirectToAction("Details", new { id = artist.ArtistId });
                }
            }

            return actionResult;
        }
    }
}
