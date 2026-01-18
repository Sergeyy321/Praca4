using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;

namespace WebApplication1.Controllers;

public class ApiTestController : Controller
{
    private readonly IHttpClientFactory _httpFactory;

    public ApiTestController(IHttpClientFactory httpFactory)
    {
        _httpFactory = httpFactory;
    }

    public async Task<IActionResult> Index()
    {
        var client = _httpFactory.CreateClient("Api");
        try
        {
            var res = await client.GetFromJsonAsync<object>('/' + "api/protected/test");
            ViewBag.Result = res;
        }
        catch (Exception ex)
        {
            ViewBag.Error = ex.Message;
        }
        return View();
    }
}
