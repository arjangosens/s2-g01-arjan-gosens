using Microsoft.AspNetCore.Mvc;
using RecordBox_Application.DataTransferObjects.Artist;
using RecordBox_Application.DataTransferObjects.Release;
using RecordBox_Application.Interfaces;
using RecordBox_Application.ViewModels.Artist;
using RecordBox_Application.ViewModels.Release;

namespace RecordBox_WebApp.Controllers
{
    public class ReleasesController : Controller
    {
        private readonly IReleaseRepository _releaseRepository;
        private readonly IArtistRepository _artistRepository;

        public ReleasesController(IReleaseRepository releaseRepository, IArtistRepository artistRepository)
        {
            _releaseRepository = releaseRepository;
            _artistRepository = artistRepository;
        }

        public IActionResult Details(Guid id)
        {
            IActionResult actionResult = NotFound();

            ReleaseDTO? releaseDTO = _releaseRepository.GetById(id);

            if (releaseDTO != null)
            {
                ReleaseDetailVM releaseDetailVM = new ReleaseDetailVM(releaseDTO.ReleaseId, releaseDTO.Name, releaseDTO.ReleaseType) { 
                    ReleaseDate = releaseDTO.ReleaseDate,
                    Genre = releaseDTO.Genre,
                    ImageUrl = releaseDTO.ImageUrl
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

            ArtistDTO? mainArtist = _artistRepository.GetById(id);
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
                if (model.ReleaseId != null)
                {

                }
                else if (model.InitialArtistId != null)
                {
                    Guid releaseId = Guid.NewGuid();
                    Guid artistId = (Guid)model.InitialArtistId;

                    ReleaseCreationDTO releaseCreationDTO = new ReleaseCreationDTO(releaseId, artistId, model.Name!, model.ReleaseType)
                    {
                        ReleaseDate = model.ReleaseDate,
                        Genre = model.Genre,
                        ImageUrl = model.ImageUrl
                    };
                    _releaseRepository.Create(releaseCreationDTO);

                    //TODO: Navigate to release details instead of artist
                    actionResult = RedirectToAction("Details", "Artists", new { id = artistId });
                }
            }

            return actionResult;
        }
    }
}
