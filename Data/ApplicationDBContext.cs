using System.Text.Json;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic.CompilerServices;
using TP1.Models;

namespace TP1.Data;


public class ApplicationDBContext : DbContext
{
    public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options)
    :base(options){ }
    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<Genre> Genres => Set<Genre>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Genre>().HasData(
            new Genre { Id = 1, Name = "Action" },
            new Genre { Id = 2, Name = "Comedy" },
            new Genre { Id = 3, Name = "Drama" }); 
        modelBuilder.Entity<Movie>().HasData(
            new Movie { Id = 1, Name = "aot", IsAvailable = true },
            new Movie { Id = 2, Name = "DBZ" ,IsAvailable = true },
            new Movie { Id = 3, Name = "Naruto" ,IsAvailable = true});
        var path = Path.Combine(AppContext.BaseDirectory, "Data", "Seed", "genres.json");
        var genres = JsonSerializer.Deserialize<List<Genre>>(
                         File.ReadAllText(path),
                         new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                     ?? new List<Genre>();
        modelBuilder.Entity<Genre>().HasData(genres);
        var action = 500;
        var scienceFiction = 502;
        modelBuilder.Entity<Movie>().HasData(
            new Movie { Id = 16, Name = "Inception", GenreId = scienceFiction, IsAvailable = true },
            new Movie { Id = 17, Name = "Gladiator", GenreId = action, IsAvailable = true },

            new Movie { Id = 18, Name = "Interstellar", GenreId = scienceFiction, IsAvailable = true });
    }
        
    
}