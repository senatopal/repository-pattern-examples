using Microsoft.EntityFrameworkCore;
using RepositoryDesignPattern.Models;

namespace RepositoryDesignPattern.Data
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<FlightTelemetry> FlightTelemetries { get; set; }
        public DbSet<Vessel> Vessels { get; set; }
    }
}
