using MeetingApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace MeetingApp.Controllers
{
    public class HomeController : Controller
    {
        //localhost
        //localhost/home
        //localhost/home/index
        public IActionResult Index()
        {
            int saat = DateTime.Now.Hour;
            // ViewBag.Selamlama = saat > 12 ? "Günaydın" : "İyi Günler";
            // ViewBag.UserName = "Mehmet Kadir Güngör";
            //ViewBag ile bu işlemi yaptığımızda sayfalar tarafından direkt erişilir. cshtml sayfasında model olarak belirtmemize gerek kalmaz.

            ViewData["Selamlama"] = saat > 12 ? "İyi Günler" : "Günaydın";
            int UserCount = Repository.Users.Where(info => info.WillAttend == true).Count();
            //ViewData["UserName"] = "Mehmet Kadir GÜNGÖR";

            //ViewBag, ViewData önemli metotlardır.

            var meetingInfo = new MeetingInfo()
            {
                Id = 1,
                Location = "İstanbul Abc Kongre Merkezi",
                Date = new DateTime(2025, 09, 10, 20, 0, 0),
                NumberofPeople = UserCount

            };


            return View(meetingInfo);
        }
    }
}