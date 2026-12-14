using Microsoft.EntityFrameworkCore;
using MongoDB.EntityFrameworkCore.Extensions;

namespace TP1.Models;

public class ReviewDBContext : DbContext
{
    public ReviewDBContext(DbContextOptions<ReviewDBContext> options): base(options)
    {
    }
    public DbSet<Review> Reviews { get; init; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Review>()
            .ToCollection("Reviews");
    }

}