using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver.Linq;
using TP1.Data;
using TP1.Models;
using TP1.Service;

namespace TP1.Controllers;

public class GenreController : Controller
{
    
    private readonly IGenreService _genreService;
    public GenreController(IGenreService genreService)
    {
        
        _genreService = genreService;
    }
    

    public async Task<ActionResult> Index()
    {
        var genres = await _genreService.GetAllGenresAsync();
        return View(genres);
    }
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name")] Genre genre)
    {
        if (!ModelState.IsValid) return View(genre);
        await _genreService.AddGenreAsync(genre);
        return RedirectToAction(nameof(Index));
    }
}
