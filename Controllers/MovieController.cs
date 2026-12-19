using System.Collections;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TP1.Data;
using TP1.Models;
using TP1.Service;
using TP1.VM;

namespace TP1.Controllers;


public class MovieController : Controller
{
    
    private readonly IMovieService _movieService;
    private readonly IGenreService _genreService;
    private readonly IReviewService _reviewService;
    private readonly IRentalService _rentalService;
    private readonly UserManager<AppUser> _userManager;
    private readonly ICustomerService _customerService;
    public MovieController( IReviewService reviewService,IRentalService rentalService,IMovieService movieService,IGenreService genreService,UserManager<AppUser> userManager,ICustomerService customerService)
    {
        
        _genreService = genreService;
        _reviewService = reviewService;
        
        _rentalService = rentalService;
        _movieService = movieService;
        _userManager = userManager;
        _customerService = customerService;

    }


    [AllowAnonymous]
    [Route("/movies")]
    public async Task<IActionResult> Index(
        bool next = false,
        bool precedent = false,
        int page = 0)
    {
        // Navigate between pages
        if (next)
            page++;

        if (precedent)
            page--;

        page = Math.Max(0, page);

        int pageSize = 5;
        
        var movies = await _movieService.GetMoviesPagedAsync(page, pageSize);

        ViewBag.Page = page;
        ViewBag.PageCount = pageSize;

        return View(movies);
    }
    [AllowAnonymous]
    [Route("/movies/{id:int}")]
    public async Task<IActionResult> Details(int id)
    {
        Movie? movie = await  _movieService.GetMovieAsync(id);
        List<Review> movieReviews = await _reviewService.GetByMovieIdAsync(id);
        MovieDetailsVM transmitted = new MovieDetailsVM
        {
            movie = movie,
            review = movieReviews
        };
        double averageRating = movieReviews.Any()
            ? movieReviews.Average(r => r.Rating)
            : 0;
        ViewData["AverageRating"] = averageRating;

        return View(transmitted);
    }
    [Authorize(Roles = "Admin")]
    [Route("/movies/create")]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        ViewBag.Genres = new SelectList(
            await _genreService.GetAllGenresAsync(),
            "Id",
            "Name"
        );

        return View();
    }
    [Authorize(Roles = "Admin")]
    [Route("/movies/create")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Movie movie)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Genres = new SelectList(
                await _genreService.GetAllGenresAsync(),
                "Id",
                "Name"
            );

            return View(movie);
        }

        await _movieService.AddMovieAsync(movie);

        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("/movies/edit/{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
        Movie? movie = await _movieService.GetMovieAsync(id);
        
        if(movie == null)
            return RedirectToAction(nameof(Index));
        
        ViewBag.Genres = new SelectList(
            await _genreService.GetAllGenresAsync(),
            "Id",
            "Name"
        );

        
            
        return View(movie);
    }
    
    [Authorize(Roles = "Admin")]
    [HttpPost("/movies/edit/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Movie movie)
    {
        Movie? oldMovie = await _movieService.GetMovieAsync(id);
        if (oldMovie == null)
        {
            return RedirectToAction(nameof(Index));


        }

        oldMovie.Name = movie.Name;
        oldMovie.GenreId = movie.GenreId;
        oldMovie.Genre = movie.Genre;
        await _movieService.UpdateMovieAsync(oldMovie);
        return RedirectToAction(nameof(Index));

    }
    [Authorize(Roles="Admin")]
    [HttpGet("/movies/delete/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        Movie? movie = await _movieService.GetMovieAsync(id);
        if (movie == null)
        {
            return RedirectToAction(nameof(Index));
        }

        return View(movie);

    }
    
    [Authorize(Roles = "Admin")]
    [HttpPost("/movies/delete/{id:int}")]
    [ValidateAntiForgeryToken]

    public async Task<IActionResult> Delete(int id, bool confirm)
    {
        if (!confirm)
            return RedirectToAction(nameof(Index));

        var movie = await _movieService.GetMovieAsync(id);

        if (movie == null)
            return NotFound();

        await _movieService.RemoveMovieAsync(movie);

        return RedirectToAction(nameof(Index));
    }
    
    [Authorize]
    [AutoValidateAntiforgeryToken]
    [HttpPost("/Rental/Louer/{id:int}")]
    public async Task<IActionResult> Rent(int id)
    {
        AppUser? user = await _userManager.GetUserAsync(User);
        Customer customer =await  _customerService.GetOrCreateForUserAsync(user);
        
        Movie? movie = await _movieService.GetMovieAsync(id);
        if (movie == null)

            return RedirectToAction(nameof(Index));

        if (movie.IsAvailable == false)
        {
            TempData["Error"] = "Ce Film n'est pas eligible pour la location";
            return RedirectToAction(nameof(Details), new { id });


        }

        try
        {
            await _rentalService.add_rental(movie, customer);
        }
        catch (DbUpdateConcurrencyException)
        {
            TempData["Error"] = "Ce film vient d'être loué par un autre client.";
            return RedirectToAction(nameof(Details), new { id });
        }
        
        TempData["Success"] = "Location effectuée avec succès !";
        return  RedirectToAction(nameof(RentIndex));




    }


    [Authorize]
    [HttpGet("/movies/rate/{id:int}")]
    public async Task<IActionResult> Rate(int id)
    {
        var movie =await _movieService.GetMovieAsync(id);

        if (movie == null)
            return NotFound();

        
        return View(new Review
        {
            MovieId = movie.Id
        });
    }
    
    [Authorize]
    [AutoValidateAntiforgeryToken]
    [HttpPost("/movies/rate/{id:int}")]
    public async Task<IActionResult> Rate(int id,[Bind(nameof(Review.Rating), nameof(Review.Comment), nameof(Review.Spoiler))] Review review, string? TagsInput)
    {
        review.MovieId = id;

        // Tags is filled manually from TagsInput, so don't validate the bound value
        ModelState.Remove(nameof(Review.Tags));
        
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Erreur d'ajout de Review";
            return View(review); // keeps the user's input and shows validation messages
        }

        review.Tags = (TagsInput ?? "")
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .ToList();

        await _reviewService.AddReviewAsync(review);
        TempData["Success"] = "Review Ajouté Avec succés !";
        return RedirectToAction(nameof(Details), new { id });
    }
    [Authorize]
    [HttpGet("/Rent/MesLocations")]
    public async Task<IActionResult> RentIndex()
    {
        AppUser? user = await _userManager.GetUserAsync(HttpContext.User);
        Customer customer = await _customerService.GetOrCreateForUserAsync(user);
        List<Rental> rentals = await _customerService.GetAllRentalsAsync(customer.Id);
        return  View(rentals);
    }

    // MovieController
    [Authorize]
    [HttpGet("/Rental/Details/{id:int}")]
    public async Task<IActionResult> RentalDetails(int id)
    {
        var rental = await _rentalService.GetRentalAsync(id);
        
        if (rental == null) return NotFound();
        AppUser? user = await _userManager.GetUserAsync(User);
        Customer customer =await  _customerService.GetOrCreateForUserAsync(user);
        if(rental.CustomerId !=customer.Id) return Forbid();
        return View(rental);
    }





}



