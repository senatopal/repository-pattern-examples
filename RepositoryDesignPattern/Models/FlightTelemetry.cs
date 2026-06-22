namespace RepositoryDesignPattern.Models
{
    public class FlightTelemetry
    {
        public int Id {  get; set; }
        public string TailNumber { get; set; }
        public int Altitude { get; set; }
        public bool IsAirborne {  get; set; }

    }
}
