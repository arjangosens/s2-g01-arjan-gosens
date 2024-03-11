using Microsoft.AspNetCore.Mvc;
using RecordBox_Application.DataTransferObjects;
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

        [HttpPost]
        public IActionResult Create([Bind("Name,Description,ImageUrl")] ModifyArtistVM modifyArtistVM)
        {
            IActionResult actionResult = BadRequest();
            if (ModelState.IsValid)
            {
                ArtistDTO artistDTO = new ArtistDTO(new Guid(), modifyArtistVM.Name!, modifyArtistVM.Description, modifyArtistVM.ImageUrl);
                _artistRepository.Create(artistDTO);
                actionResult = RedirectToAction("Index");
            }
            return actionResult;
        }
    }
}
