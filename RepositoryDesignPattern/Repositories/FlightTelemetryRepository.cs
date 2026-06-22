using RepositoryDesignPattern.Data;
using RepositoryDesignPattern.Models;

namespace RepositoryDesignPattern.Repositories
{
    public class FlightTelemetryRepository : IFlightTelemetryRepository
    {
        private readonly AppDbContext _context;

        public FlightTelemetryRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<FlightTelemetry> GetAllFlights()
        {
            return _context.FlightTelemetries.ToList();
        }

        public FlightTelemetry GetFlightById(int id)
        {
            return _context.FlightTelemetries.Find(id);
        }

        public void AddFlight(FlightTelemetry flight)
        {
            _context.FlightTelemetries.Add(flight);
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}