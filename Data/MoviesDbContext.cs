using Microsoft.EntityFrameworkCore;
using MovieApiAssignment4.Models;

namespace MovieApiAssignment4.Data
{
    public class MoviesDbContext : DbContext
    {
        public MoviesDbContext(DbContextOptions<MoviesDbContext> options) : base(options)
        {
        }

        public DbSet<Movie> Movies { get; set; }
    }
}