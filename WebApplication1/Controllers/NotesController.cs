using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

public class NotesController : Controller
{
    private readonly IHttpClientFactory _httpFactory;

    public NotesController(IHttpClientFactory httpFactory)
    {
        _httpFactory = httpFactory;
    }

    public async Task<IActionResult> Index()
    {
        var client = _httpFactory.CreateClient("Api");
        try
        {
            var notes = await client.GetFromJsonAsync<List<NoteDto>>("api/notes");
            return View(notes ?? new List<NoteDto>());
        }
        catch (Exception ex)
        {
            ViewBag.Error = ex.Message;
            return View(new List<NoteDto>());
        }
    }

    [HttpGet]
    public IActionResult Create() => View(new CreateNoteModel());

    [HttpPost]
    public async Task<IActionResult> Create(CreateNoteModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var client = _httpFactory.CreateClient("Api");
        var res = await client.PostAsJsonAsync("api/notes", new { title = model.Title, content = model.Content });
        if (res.IsSuccessStatusCode) return RedirectToAction("Index");
        ModelState.AddModelError(string.Empty, "Failed to create note");
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var client = _httpFactory.CreateClient("Api");
        var res = await client.DeleteAsync($"api/notes/{id}");
        return RedirectToAction("Index");
    }
}

public record NoteDto(int Id, string Title, string? Content);
public class CreateNoteModel { public string Title { get; set; } = string.Empty; public string? Content { get; set; } }
