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

        // TODO: Remove these and use services instead
        private readonly IReleaseDal _releaseRepository;
        private readonly IArtistDal _artistRepository;

        public ReleasesController(IReleaseDal releaseRepository, IArtistDal artistRepository)
        {
            _releaseService = new ReleaseService(releaseRepository);
            _artistService = new ArtistService(artistRepository);
        }

        public IActionResult Details(Guid id)
        {
            IActionResult actionResult = NotFound();

            Release? release = _releaseService.GetById(id);

            if (release != null)
            {
                ReleaseDetailVM releaseDetailVM = new ReleaseDetailVM(release.ReleaseId, release.Name, release.ReleaseType) { 
                    ReleaseDate = release.ReleaseDate,
                    Genre = release.Genre,
                    ImageUrl = release.ImageUrl,
                    Songs = release.Songs
                };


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

                    //TODO: Navigate to release details instead of artist
                    actionResult = RedirectToAction("Details", "Artists", new { id = artistId });
                }
            }

            return actionResult;
        }
    }
}
