using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RepositoryDesignPattern.Data;
using RepositoryDesignPattern.Models;
using RepositoryDesignPattern.Repositories;

namespace RepositoryDesignPattern.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VesselController : ControllerBase
    {
        private readonly IVesselRepository _repository;

        public VesselController(IVesselRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public IActionResult GetAllVessel()
        {
            var vessels = _repository.GetAllVessels();
            return Ok(vessels);
        }
        [HttpGet("{id}")]

        public IActionResult GetVessel(int id)
        {
            var vessel=_repository.GetVesselById(id);
            if (vessel == null)
            {
                return NotFound($" There is no {id} in vessels");
            }
            return Ok(vessel);
        }
        [HttpGet("ship-ping")]
        public IActionResult RadarPing()
        {
            return Ok("The system is availabe");
        }

        [HttpPost]
        public IActionResult CreateFlight([FromBody] Vessel newVessel)
        {
            _repository.AddVessel(newVessel);
            _repository.Save();

            return Ok("Added new vessel to the database succesfully");
        }

    }
}
