using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver.Linq;
using TP1.Data;
using TP1.Models;

namespace TP1.Controllers;

public class GenreController : Controller
{
    private readonly ApplicationDBContext _context;  
    public GenreController(ApplicationDBContext context) => _context = context;

    public async Task<ActionResult> Index()
    {
        var genres = await EntityFrameworkQueryableExtensions
            .ToListAsync(_context.Genres.AsNoTracking());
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
        _context.Genres.Add(genre);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
