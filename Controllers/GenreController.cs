using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver.Linq;
using TP1.Data;
using TP1.Models;
using TP1.Service;

namespace TP1.Controllers;

[Authorize]
public class GenreController : Controller
{
    
    private readonly IGenreService _genreService;
    private readonly IMovieService _movieService;
    public GenreController(IGenreService genreService,IMovieService movieService)
    {
        
        _genreService = genreService;
        _movieService = movieService;
    }
    
    [AllowAnonymous]
    public async Task<ActionResult> Index()
    {
        var genres = await _genreService.GetAllGenresAsync();
        return View(genres);
    }
    
    [AllowAnonymous]
    [Route("[controller]/[action]/{id}")]
    public async Task<IActionResult> Details(int id, int page = 0)
    {
        page = Math.Max(0, page);
        const int pageSize = 5;

        Genre? genre = await _genreService.GetGenreAsync(id);
        if (genre == null)
            return NotFound();

        int total = await _movieService.CountAvailableAsync(genre);
        int pageCount = (int)Math.Ceiling(total / (double)pageSize);

        List<Movie> movies = await _movieService.ListAvailableAsync(genre, page, pageSize, m => true);

        ViewBag.GenreId = id;
        ViewBag.Page = page;
        ViewBag.PageCount = pageCount;
        return View(movies);
    }
    
    [Authorize(Roles = "Admin")]
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }
    
    
    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name")] Genre genre)
    {
        if (!ModelState.IsValid) return View(genre);
        await _genreService.AddGenreAsync(genre);
        return RedirectToAction(nameof(Index));
    }
}
