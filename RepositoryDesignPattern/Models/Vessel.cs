namespace RepositoryDesignPattern.Models
{
    public class Vessel
    {
        public int Id {get; set; }
        public string VesselName {get; set; }
        public int SpeedInKnots { get; set; }
        public int DestinationPort { get; set; }
    }
}
