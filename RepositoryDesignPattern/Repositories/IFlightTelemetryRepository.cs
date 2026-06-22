using RepositoryDesignPattern.Models;

namespace RepositoryDesignPattern.Repositories
{
    public interface IFlightTelemetryRepository
    {
        IEnumerable<FlightTelemetry> GetAllFlights();

        FlightTelemetry GetFlightById(int id);
        void AddFlight(FlightTelemetry flight);
        void Save();
    }
}
