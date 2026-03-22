using System.Security.Claims;
using InfoSoftAbstraction.IService;
using InfoSoftModel;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InfoSoftCrudExpression.Controllers.BaseController
{
    [Authorize]
    public class LogInController : Controller
    {
        
        private readonly ILogInService _logInService;
        private readonly IConfiguration _config;

        public  LogInController(ILogInService logInService,IConfiguration configuration)
        {
            _logInService = logInService;
            _config = configuration;

        }

        [AllowAnonymous]
        public IActionResult Index()
        {
            return View();
        }
        [AllowAnonymous]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Login");
        }
        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Submit([FromBody] LogInModel login)
        {
            try
            {
                var user = await _logInService.GetLogin(login);

                if (user != null)
                {
                    string jwtSecret = _config["JwtSettings:SecretKey"]!;
                    var token = JwtHelper.GenerateJwtToken(user, jwtSecret);
                    string profileImagePath;
                    if (!string.IsNullOrEmpty(user.ProfileImage))
                    {
                        profileImagePath = user.ProfileImage.Replace("wwwroot", "").Replace("\\", "/");
                        if (!profileImagePath.StartsWith("/"))
                            profileImagePath = "/" + profileImagePath;
                    }
                    else
                    {
                        profileImagePath = "/images/default-profile.png";
                    }
                    
                    HttpContext.Session.SetString("UserName", user.UserName ?? user.UserEmail);
                    HttpContext.Session.SetString("UserEmail", user.UserEmail);
                    HttpContext.Session.SetString("ProfileImage", profileImagePath);
                    HttpContext.Session.SetString("RoleId", user.RoleId.ToString() ?? "0");
                    HttpContext.Session.SetString("UserId", user.UserId.ToString() ?? "0");
                    HttpContext.Session.SetString("EmpCode", user.EmpCode ?? string.Empty);
                    HttpContext.Session.SetString("JwtToken", token);
                   
                    var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.UserName ?? user.UserEmail),
                new Claim(ClaimTypes.Role, user.RoleId.ToString() ?? "0"),
                new Claim(ClaimTypes.Email, user.UserEmail),
                new Claim("ProfileImage", profileImagePath),
                new Claim("RoleId", user.RoleId.ToString() ?? "0"),
                new Claim("UserId", user.UserId.ToString() ?? "0"),
                new Claim("EmpCode", user.EmpCode ?? string.Empty),
                new Claim("JwtToken", token),
            };

                    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    var principal = new ClaimsPrincipal(identity);
                    var authProperties = new AuthenticationProperties
                    {
                        IsPersistent = true,  // survives browser close
                        ExpiresUtc = DateTime.UtcNow.AddMinutes(10)
                    };

                    await HttpContext.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        principal,  
                        authProperties);
                    //await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                    return Ok(new { success = true, message = "Login successful" });
                }

                return Ok(new { success = false, message = "Invalid email or password" });
            }
            catch (Exception ex)
            {
                // Optional: log error
                Console.WriteLine($"Login Error: {ex.Message}");
                return StatusCode(500, new { message = "An error occurred while processing login." });
            }
        }

        public static class LoggedInUserHelper
        {
            //public static string GetClaim(ClaimsPrincipal user, string claimType)
            //{
            //    return user?.FindFirst(claimType)?.Value ?? string.Empty;
            //}
            public static string GetClaim(ClaimsPrincipal user, string claimType)
       => user?.FindFirst(claimType)?.Value ?? string.Empty;

            public static string UserId(ClaimsPrincipal user) => GetClaim(user, "UserId");
            public static string ProfileImage(ClaimsPrincipal user) => GetClaim(user, "ProfileImage");
        }

        //Create Login Account page
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Edit()
        {
            return View();
        }

        //User Register page
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Edit([FromBody] LogInModel user)
        {
            var result = await _logInService.AddUser(user);

            if (result == -1)
            {
                return Json(new { success = false, message = "Email Id already exists." });
            }

            return Json(new { success = true, message = "User created successfully." });
        }
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Forgot()
        {
            return View();
        }
        //Forgot password page
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Forgot([FromBody] LogInModel user)
        {
            var result = await _logInService.ForgotPassword(user);

            if (result == -1)
            {
                return Json(new { success = false, message = "User Not Exits" });
            }

            return Json(new { success = true, message = "User created successfully." });
        }

       

        [AllowAnonymous]
        public IActionResult SesExpire(string? returnUrl = null)
        {
            if (!string.IsNullOrEmpty(returnUrl))
                ViewBag.Message = "Session expired. Please log in again.";

            return View();
        }


    }
}
