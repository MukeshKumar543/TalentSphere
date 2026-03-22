using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InfoSoftCrudExpression.Areas.Admin.BaseController
{
    [Authorize]
    [Area("Admin")]
    public class HomeController : BaseController
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            var userId = User.FindFirst("UserId")?.Value;
            var rollId = User.FindFirst("RollId")?.Value;
            var profileImage = User.FindFirst("ProfileImage")?.Value;
            var userName = User.Identity.Name;

            ViewBag.UserId = userId;
            ViewBag.RollId = rollId;
            ViewBag.ProfileImage = profileImage;
            ViewBag.UserName = userName;

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        //[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        //public IActionResult Error()
        //{
        //    return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        //}
    }
}
