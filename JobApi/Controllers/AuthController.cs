using JobApi.Dtos;
using JobApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace JobApi.Controllers;

public class AuthController : Controller
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Register(RegisterApplicantDto request)
    {
        if (!ModelState.IsValid)
        {
            return View(request);
        }

        var applicant = await _authService.RegisterAsync(request);

        if (applicant == null)
        {
            ViewBag.Error = "Username already exists";
            return View(request);
        }

        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginDto request)
    {
        if (!ModelState.IsValid)
        {
            return View(request);
        }

        var token = await _authService.LoginAsync(request);

        if (token == null)
        {
            ViewBag.Error = "Invalid Username or Password";
            return View(request);
        }

        Response.Cookies.Append("JwtToken", token, new CookieOptions
        {
            HttpOnly = true,
            Secure = false, 
            Expires = DateTimeOffset.UtcNow.AddDays(1)
        });

        return RedirectToAction("Index", "Home");
    }


    public IActionResult Logout()
    {
        Response.Cookies.Delete("JwtToken");

        return RedirectToAction(nameof(Login));
    }
}