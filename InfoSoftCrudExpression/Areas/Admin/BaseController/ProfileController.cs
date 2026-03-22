using InfoSoftAbstraction.IService;
using InfoSoftModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InfoSoftCrudExpression.Areas.Admin.BaseController
{
    [Authorize]
    [Area("Admin")]
    public class ProfileController : Controller
    {
        private readonly IProfileService _profileService;
        public ProfileController(IProfileService profileService)
        {
            _profileService = profileService;
        }
        public async Task<ActionResult> Edit(int id)
        {
            var model = new ProfileModel();
            if (id != 0)
            {
                var data = await  _profileService.GetProfileById(id);
                return View(data);
            }
            return View("Edit", model);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(ProfileModel profile)
        {
            if (profile.ProfileImage != null && profile.ProfileImage.Length > 0)
            {
                
                var fileName = Path.GetFileName(profile.ProfileImage.FileName);
                var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Images", "ProfileImage");


                if (!Directory.Exists(uploadPath))
                {
                    Directory.CreateDirectory(uploadPath);
                }
                var filePath = Path.Combine(uploadPath, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    profile.ProfileImage.CopyTo(stream);
                }

                // profile.ProfileImagePath = fileName; 
                profile.ProfileImagePath = Path.Combine("Images", "ProfileImage", fileName).Replace("\\", "/");
            }

            var result = await _profileService.AddProfile(profile);

            if (!result.Success)
            {
                ViewBag.Message = result.Message;
                return View(profile);
            }
            return RedirectToAction("Index", "Home");
        }
    }
}
