using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

public class AccountController : Controller
{
    private readonly HttpClient _http;

    public AccountController(IHttpClientFactory httpFactory)
    {
        // use named client configured in Program.cs (Api)
        _http = httpFactory.CreateClient("Api");
    }

    [HttpGet]
    public IActionResult Register() => View();

    [HttpPost]
    public async Task<IActionResult> Register(RegisterModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var res = await _http.PostAsJsonAsync("/api/auth/register", model);
        if (res.IsSuccessStatusCode)
        {
            // after registration, perform login to get JWT and store in cookie
            var loginRes = await _http.PostAsJsonAsync("/api/auth/login", new { UserName = model.UserName, Password = model.Password });
            if (loginRes.IsSuccessStatusCode)
            {
                var body = await loginRes.Content.ReadFromJsonAsync<TokenResponse>();
                var token = body?.Token;
                if (!string.IsNullOrEmpty(token))
                {
                    Response.Cookies.Append("JWT", token, new CookieOptions
                    {
                        HttpOnly = false,
                        Secure = false,
                        SameSite = SameSiteMode.Lax
                    });
                }
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Message = "Registered successfully (login failed)";
            return View();
        }

        var text = await res.Content.ReadAsStringAsync();
        ModelState.AddModelError(string.Empty, text);
        return View(model);
    }

    [HttpGet]
    public IActionResult Login() => View();

    [HttpPost]
    public async Task<IActionResult> Login(LoginModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var res = await _http.PostAsJsonAsync("/api/auth/login", model);
        if (res.IsSuccessStatusCode)
        {
            var body = await res.Content.ReadFromJsonAsync<TokenResponse>();
            var token = body?.Token;
            if (!string.IsNullOrEmpty(token))
            {
                // save token in cookie for subsequent requests
                Response.Cookies.Append("JWT", token, new CookieOptions
                {
                    HttpOnly = false,
                    Secure = false,
                    SameSite = SameSiteMode.Lax
                });
            }
            return RedirectToAction("Index", "Home");
        }

        ModelState.AddModelError(string.Empty, "Login failed");
        return View(model);
    }

    public IActionResult Logout()
    {
        if (Request.Cookies.ContainsKey("JWT"))
        {
            Response.Cookies.Delete("JWT");
        }
        return RedirectToAction("Index", "Home");
    }

    private class TokenResponse { public string? Token { get; set; } }
}
