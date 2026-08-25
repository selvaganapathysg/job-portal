using JobApi.Dtos;
using JobApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace JobApi.Controllers;

public class EmployerAuthController : Controller
{
    private readonly IEmployerAuthService _authService;

    public EmployerAuthController(IEmployerAuthService authService)
    {
        _authService = authService;
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Register(RegisterEmployerDto dto)
    {
        if (!ModelState.IsValid)
        {
            return View(dto);
        }

        var employer = await _authService.RegisterAsync(dto);

        if (employer == null)
        {
            ViewBag.Error = "Company already exists";
            return View(dto);
        }

        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginEmployerDto request)
    {
        if (!ModelState.IsValid)
        {
            return View(request);
        }

        var token = await _authService.LoginAsync(request);

        if (token == null)
        {
            ViewBag.Error = "Invalid Email or Password";
            return View(request);
        }

        // Store JWT in Cookie
        Response.Cookies.Append("JwtToken", token, new CookieOptions
        {
            HttpOnly = true,
            Secure = false, // Change to true in production
            Expires = DateTimeOffset.UtcNow.AddDays(1)
        });

        return RedirectToAction("Index", "Job");
    }

    public IActionResult Logout()
    {
        Response.Cookies.Delete("JwtToken");

        return RedirectToAction(nameof(Login));
    }
}