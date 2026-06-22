using RepositoryDesignPattern.Models;
using RepositoryDesignPattern.Data;

namespace RepositoryDesignPattern.Repositories
{
    public class VesselRepository: IVesselRepository
    {
        private readonly AppDbContext _context;

        public VesselRepository(AppDbContext context)
        {
            _context = context;

        }
        public IEnumerable<Vessel> GetAllVessels()
        {
            return _context.Vessels.ToList();
        }
        public Vessel GetVesselById(int id) 
        {
            return _context.Vessels.Find(id);
        }
        public void AddVessel(Vessel vessel) 
        {
            _context.Vessels.Add(vessel);
        }
        public void Save()
        {
            _context.SaveChanges();
        }
}
}
