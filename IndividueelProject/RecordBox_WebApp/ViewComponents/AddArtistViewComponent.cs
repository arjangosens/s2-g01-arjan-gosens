using Microsoft.AspNetCore.Mvc;

namespace RecordBox_WebApp.ViewComponents
{
    public class AddArtistViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
