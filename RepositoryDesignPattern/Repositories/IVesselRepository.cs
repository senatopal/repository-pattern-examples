using RepositoryDesignPattern.Models;

namespace RepositoryDesignPattern.Repositories
{
    public interface IVesselRepository
    {
        IEnumerable<Vessel> GetAllVessels();
        Vessel GetVesselById(int id);
        void AddVessel(Vessel vessel);
        void Save();
    }
}
