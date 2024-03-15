using Microsoft.AspNetCore.Mvc;
using RecordBox_Application.DataTransferObjects.Artist;
using RecordBox_Application.Interfaces;
using RecordBox_Application.ViewModels.Artist;

namespace RecordBox_WebApp.Controllers
{
    public class ArtistsController : Controller
    {
        private readonly IArtistRepository _artistRepository;

        public ArtistsController(IArtistRepository artistRepository)
        {
            _artistRepository = artistRepository;
        }

        public IActionResult Index()
        {
            ArtistOverviewVM artistOverviewVM = new ArtistOverviewVM();

            List<ArtistDTO> artists = _artistRepository.GetAll();
            foreach (ArtistDTO artistDTO in artists)
            {
                artistOverviewVM.Artists.Add(new ArtistItemVM(artistDTO.ArtistId, artistDTO.Name, artistDTO.ImageUrl));
            }

            return View(artistOverviewVM);
        }

        public IActionResult Details(Guid id)
        {
            IActionResult actionResult = NotFound();
            ArtistDTO? artistDTO = _artistRepository.GetById(id);

            if (artistDTO != null)
            {
                ArtistDetailVM artistDetailVM = new ArtistDetailVM(artistDTO.ArtistId, artistDTO.Name, artistDTO.Description, artistDTO.ImageUrl);
                actionResult = View(artistDetailVM);
            }

            return actionResult;
        }
        [HttpGet]
        public IActionResult Create()
        {
            ModifyArtistVM modifyArtistVM = new ModifyArtistVM();
            return View("Modify", modifyArtistVM);
        }

        [HttpGet]
        public IActionResult Edit(Guid id)
        {
            IActionResult actionResult = NotFound();
            ArtistDTO? artistDTO = _artistRepository.GetById(id);

            if (artistDTO != null)
            {
                ModifyArtistVM modifyArtistVM = new ModifyArtistVM(artistDTO.ArtistId, artistDTO.Name, artistDTO?.Description, artistDTO?.ImageUrl);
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
                    ArtistDTO artistDTO = new ArtistDTO(model.ArtistId.Value, model.Name!, model.Description, model.ImageUrl);
                    _artistRepository.Update(artistDTO);

                    actionResult = RedirectToAction("Details", new { id = artistDTO.ArtistId });
                }
                else
                {
                    ArtistDTO artistDTO = new ArtistDTO(Guid.NewGuid(), model.Name!, model.Description, model.ImageUrl);
                    _artistRepository.Create(artistDTO);

                    actionResult = RedirectToAction("Index");
                }
            }

            return actionResult;
        }

        public IActionResult Delete(Guid id)
        {
            _artistRepository.Delete(id);
            return RedirectToAction("Index");
        }
    }
}
