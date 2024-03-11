using Microsoft.AspNetCore.Mvc;
using RecordBox_Application.DataTransferObjects;
using RecordBox_Application.Interfaces;
using RecordBox_Application.ViewModels.Artist;

namespace RecordBox_WebApp.Controllers
{
    public class ArtistsController : Controller
    {
        private IArtistRepository _artistRepository;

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
    }
}
